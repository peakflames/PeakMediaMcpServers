namespace PeakMediaStubAuthorizationServer;

/// <summary>A person the stub signs in.</summary>
public sealed record StubUser(string Subject, string Email, IReadOnlyList<string> Groups)
{
    /// <summary>A stable Okta-like subject derived from the email address.</summary>
    public static StubUser For(string email, params string[] groups)
    {
        var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(email)));
        return new StubUser($"00u{hash[..17]}", email, groups);
    }
}

/// <summary>One request the stub received, for assertions.</summary>
public sealed record StubRequest(string Method, string Path, IReadOnlyDictionary<string, string> Parameters, string? Authorization);

/// <summary>
/// Test double for the organization's OIDC provider (Okta), on real Kestrel at
/// <c>http://127.0.0.1:&lt;free port&gt;</c>. Serves discovery, JWKS, <c>/authorize</c> (auto-approves
/// the configured next user, or refuses with an OAuth error) and <c>/token</c> (checks the client
/// secret — <c>client_secret_basic</c> or <c>client_secret_post</c> — and PKCE, returns an RS256 ID token with <c>iss</c>, <c>aud</c>, <c>sub</c>, <c>email</c>,
/// <c>groups</c>, <c>nonce</c>, <c>exp</c>). Records every request. Tests never call real Okta.
/// <para>
/// With <c>keepsProviderSession</c> (off by default) it also behaves like a provider that keeps its own
/// session: approving a sign-in sets a session cookie; <c>/authorize</c> without a live session shows a
/// sign-in page (<see cref="SignInPageHeading"/>) whose submit approves the next user; discovery publishes
/// an <c>end_session_endpoint</c> (<c>/logout</c>) that ends the session and returns to
/// <c>post_logout_redirect_uri</c> with the given <c>state</c>. Like a real provider, <c>/logout</c> refuses an
/// <c>id_token_hint</c> it did not sign for this client and a return address other than the signed-in
/// client's <c>/signout-callback-oidc</c>; it accepts an expired hint.
/// </para>
/// </summary>
public sealed class StubOidcIssuer : IAsyncDisposable
{
    public const string DefaultClientId = "stub-okta-client";
    public const string DefaultClientSecret = "stub-okta-client-secret";

    /// <summary>The heading of the sign-in page shown when the provider has no live session.</summary>
    public const string SignInPageHeading = "Stub provider sign-in";

    private const string SignedOutCallbackPath = "/signout-callback-oidc";

    private static readonly JsonWebTokenHandler Handler = new();

    private readonly WebApplication _app;
    private readonly RsaSecurityKey _signingKey;
    private readonly ConcurrentDictionary<string, PendingCode> _codes = new();
    private readonly ConcurrentDictionary<string, StubUser> _sessions = new();
    private readonly ConcurrentDictionary<string, byte> _clientOrigins = new();
    private readonly ConcurrentQueue<StubRequest> _requests = new();
    private readonly Lock _gate = new();
    private StubUser _nextUser = StubUser.For("pat@example.com");
    private string? _refusal;

    private StubOidcIssuer(WebApplication app, string authority, string clientSecret, bool keepsProviderSession, int port)
    {
        _app = app;
        Authority = authority;
        ClientSecret = clientSecret;
        KeepsProviderSession = keepsProviderSession;
        // Browsers send 127.0.0.1 cookies to every port, the gateway's included: a name of its own.
        SessionCookieName = $"stub_provider_session_{port}";
        _signingKey = new RsaSecurityKey(RSA.Create(2048)) { KeyId = "stub-key-1" };
    }

    public string Authority { get; }

    public string ClientId { get; } = DefaultClientId;

    public string ClientSecret { get; }

    public string AuthorizationEndpoint => $"{Authority}/authorize";

    public string EndSessionEndpoint => $"{Authority}/logout";

    /// <summary>Whether the stub keeps a provider session and publishes an end-session endpoint.</summary>
    public bool KeepsProviderSession { get; }

    private string SessionCookieName { get; }

    /// <summary>The ID-token claim the stub puts group names in (Okta federated claims cannot use <c>groups</c>).</summary>
    public string GroupsClaimName { get; set; } = "groups";

    public IReadOnlyList<StubRequest> Requests => [.. _requests];

    /// <summary>
    /// Starts the stub at <c>http://127.0.0.1:&lt;free port&gt;</c>; <paramref name="clientSecret"/> is the client
    /// secret it expects at <c>/token</c>. With <paramref name="listenOnAllInterfaces"/> (a gateway in a container
    /// reaching it through a loopback bridge) it also accepts connections on every interface; its authority stays
    /// the loopback address. With <paramref name="keepsProviderSession"/> it keeps a provider session and
    /// publishes an end-session endpoint (see the class remarks).
    /// </summary>
    public static async Task<StubOidcIssuer> StartAsync(string clientSecret = DefaultClientSecret, bool listenOnAllInterfaces = false, bool keepsProviderSession = false)
    {
        var port = FreePortFor();
        var authority = $"http://127.0.0.1:{port}";
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls(listenOnAllInterfaces ? $"http://0.0.0.0:{port}" : authority);
        var app = builder.Build();
        var stub = new StubOidcIssuer(app, authority, clientSecret, keepsProviderSession, port);
        stub.Map(app);
        await app.StartAsync();
        return stub;
    }

    /// <summary>The person the next <c>/authorize</c> signs in.</summary>
    public void SetNextUser(StubUser user)
    {
        lock (_gate)
        {
            _nextUser = user;
            _refusal = null;
        }
    }

    /// <summary>The next <c>/authorize</c> redirects back with this OAuth error instead of a code.</summary>
    public void RefuseNext(string error)
    {
        lock (_gate)
        {
            _refusal = error;
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _app.StopAsync();
        await _app.DisposeAsync();
    }

    private void Map(WebApplication app)
    {
        app.Use(async (context, next) =>
        {
            var parameters = context.Request.Query.ToDictionary(q => q.Key, q => q.Value.ToString());
            if (context.Request.HasFormContentType)
            {
                foreach (var field in await context.Request.ReadFormAsync())
                {
                    parameters[field.Key] = field.Value.ToString();
                }
            }

            _requests.Enqueue(new StubRequest(context.Request.Method, context.Request.Path, parameters, context.Request.Headers.Authorization.ToString()));
            await next();
        });

        app.MapGet("/.well-known/openid-configuration", () =>
        {
            var discovery = new Dictionary<string, object>
            {
                ["issuer"] = Authority,
                ["authorization_endpoint"] = AuthorizationEndpoint,
                ["token_endpoint"] = $"{Authority}/token",
                ["jwks_uri"] = $"{Authority}/jwks",
                ["response_types_supported"] = new[] { "code" },
                ["subject_types_supported"] = new[] { "public" },
                ["id_token_signing_alg_values_supported"] = new[] { "RS256" },
                ["code_challenge_methods_supported"] = new[] { "S256" },
                ["token_endpoint_auth_methods_supported"] = new[] { "client_secret_basic", "client_secret_post" },
            };
            if (KeepsProviderSession)
            {
                discovery["end_session_endpoint"] = EndSessionEndpoint;
            }

            return Results.Json(discovery);
        });

        app.MapGet("/jwks", () =>
        {
            var parameters = _signingKey.Rsa.ExportParameters(false);
            return Results.Json(new
            {
                keys = new[]
                {
                    new { kty = "RSA", use = "sig", alg = "RS256", kid = _signingKey.KeyId, n = Base64UrlEncoder.Encode(parameters.Modulus!), e = Base64UrlEncoder.Encode(parameters.Exponent!) },
                },
            });
        });

        app.MapGet("/authorize", (HttpContext context) => Authorize(context, context.Request.Query.ToDictionary(q => q.Key, q => q.Value.ToString()), signInSubmitted: false));

        // The sign-in page's submit (provider-session mode only).
        app.MapPost("/authorize", async (HttpContext context) =>
        {
            if (!KeepsProviderSession)
            {
                return Results.NotFound();
            }

            var form = await context.Request.ReadFormAsync();
            return Authorize(context, form.ToDictionary(f => f.Key, f => f.Value.ToString()), signInSubmitted: true);
        });

        app.MapGet("/logout", async (HttpContext context) =>
        {
            if (!KeepsProviderSession)
            {
                return Results.NotFound();
            }

            var query = context.Request.Query;
            var returnTo = query["post_logout_redirect_uri"].ToString();
            var state = query["state"].ToString();
            if (!await IsHintForThisClientAsync(query["id_token_hint"].ToString()))
            {
                return Results.BadRequest("id_token_hint was not issued by this provider for this client");
            }

            // A real provider only returns to a registered sign-out redirect URI: here, the
            // /signout-callback-oidc of a client origin that signed in through this stub.
            if (!Uri.TryCreate(returnTo, UriKind.Absolute, out var returnUri)
                || returnUri.AbsolutePath != SignedOutCallbackPath
                || !string.IsNullOrEmpty(returnUri.Query)
                || !_clientOrigins.ContainsKey(returnUri.GetLeftPart(UriPartial.Authority)))
            {
                return Results.BadRequest("post_logout_redirect_uri is not registered for this client");
            }

            if (context.Request.Cookies.TryGetValue(SessionCookieName, out var sessionId) && !string.IsNullOrEmpty(sessionId))
            {
                _sessions.TryRemove(sessionId, out _);
            }

            context.Response.Cookies.Delete(SessionCookieName);
            var separator = returnTo.Contains('?') ? '&' : '?';
            return Results.Redirect(string.IsNullOrEmpty(state) ? returnTo : $"{returnTo}{separator}state={Uri.EscapeDataString(state)}");
        });

        app.MapPost("/token", async (HttpRequest request) =>
        {
            var form = await request.ReadFormAsync();
            var expected = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes($"{Uri.EscapeDataString(ClientId)}:{Uri.EscapeDataString(ClientSecret)}"));
            var basicOk = request.Headers.Authorization.ToString() == expected;
            var postOk = string.IsNullOrEmpty(request.Headers.Authorization.ToString())
                && form["client_id"] == ClientId
                && form["client_secret"] == ClientSecret;
            if (!basicOk && !postOk)
            {
                return Results.Json(new { error = "invalid_client" }, statusCode: 401);
            }

            if (form["grant_type"] != "authorization_code" || !_codes.TryRemove(form["code"].ToString(), out var pending))
            {
                return Results.Json(new { error = "invalid_grant" }, statusCode: 400);
            }

            var challenge = Base64UrlEncoder.Encode(SHA256.HashData(Encoding.ASCII.GetBytes(form["code_verifier"].ToString())));
            if (form["redirect_uri"] != pending.RedirectUri || challenge != pending.CodeChallenge)
            {
                return Results.Json(new { error = "invalid_grant" }, statusCode: 400);
            }

            var now = DateTime.UtcNow;
            var claims = new Dictionary<string, object>
            {
                ["sub"] = pending.User.Subject,
                ["email"] = pending.User.Email,
                ["nonce"] = pending.Nonce,
                [GroupsClaimName] = pending.User.Groups.ToArray(),
            };
            var idToken = Handler.CreateToken(new SecurityTokenDescriptor
            {
                Issuer = Authority,
                Audience = ClientId,
                IssuedAt = now,
                NotBefore = now,
                Expires = now.AddMinutes(5),
                Claims = claims,
                SigningCredentials = new SigningCredentials(_signingKey, SecurityAlgorithms.RsaSha256),
            });
            return Results.Json(new { access_token = "stub-upstream-access-token", token_type = "Bearer", expires_in = 300, id_token = idToken });
        });
    }

    /// <summary>
    /// Approves (or refuses) an authorization request. In provider-session mode, a live session approves its
    /// person at once; without one, the sign-in page is shown until it is submitted, which approves the next
    /// user and starts a session.
    /// </summary>
    private IResult Authorize(HttpContext context, Dictionary<string, string> parameters, bool signInSubmitted)
    {
        var redirectUri = parameters.GetValueOrDefault("redirect_uri", string.Empty);
        var state = parameters.GetValueOrDefault("state", string.Empty);
        if (parameters.GetValueOrDefault("client_id") != ClientId || !Uri.TryCreate(redirectUri, UriKind.Absolute, out var redirect))
        {
            return Results.BadRequest("unknown client or missing redirect_uri");
        }

        _clientOrigins[redirect.GetLeftPart(UriPartial.Authority)] = 0;

        StubUser user;
        string? refusal;
        lock (_gate)
        {
            user = _nextUser;
            refusal = _refusal;
            _refusal = null;
        }

        if (refusal is not null)
        {
            return Results.Redirect($"{redirectUri}?error={Uri.EscapeDataString(refusal)}&state={Uri.EscapeDataString(state)}");
        }

        if (KeepsProviderSession)
        {
            if (context.Request.Cookies.TryGetValue(SessionCookieName, out var sessionId)
                && !string.IsNullOrEmpty(sessionId)
                && _sessions.TryGetValue(sessionId, out var sessionUser))
            {
                user = sessionUser;
            }
            else if (signInSubmitted)
            {
                var newSession = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(24));
                _sessions[newSession] = user;
                context.Response.Cookies.Append(SessionCookieName, newSession, new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Lax, Path = "/" });
            }
            else
            {
                return SignInPage(parameters);
            }
        }

        var code = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(24));
        _codes[code] = new PendingCode(user, redirectUri, parameters.GetValueOrDefault("nonce", string.Empty), parameters.GetValueOrDefault("code_challenge", string.Empty));
        return Results.Redirect($"{redirectUri}?code={Uri.EscapeDataString(code)}&state={Uri.EscapeDataString(state)}");
    }

    private static IResult SignInPage(Dictionary<string, string> parameters)
    {
        var fields = new StringBuilder();
        foreach (var (key, value) in parameters)
        {
            fields.Append($"<input type=\"hidden\" name=\"{WebUtility.HtmlEncode(key)}\" value=\"{WebUtility.HtmlEncode(value)}\">");
        }

        var html = $"<!DOCTYPE html><html lang=\"en\"><head><meta charset=\"utf-8\"><title>{SignInPageHeading}</title></head>"
            + $"<body><h1>{SignInPageHeading}</h1><form method=\"post\" action=\"/authorize\">{fields}<button type=\"submit\">Sign in</button></form></body></html>";
        return Results.Content(html, "text/html; charset=utf-8");
    }

    /// <summary>True when <paramref name="hint"/> is an ID token this stub signed for this client; its lifetime is not checked.</summary>
    private async Task<bool> IsHintForThisClientAsync(string hint)
    {
        if (string.IsNullOrEmpty(hint))
        {
            return false;
        }

        var result = await Handler.ValidateTokenAsync(hint, new TokenValidationParameters
        {
            ValidIssuer = Authority,
            ValidAudience = ClientId,
            IssuerSigningKey = _signingKey,
            ValidateLifetime = false,
        });
        return result.IsValid;
    }

    private static int FreePortFor()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }

    private sealed record PendingCode(StubUser User, string RedirectUri, string Nonce, string CodeChallenge);
}

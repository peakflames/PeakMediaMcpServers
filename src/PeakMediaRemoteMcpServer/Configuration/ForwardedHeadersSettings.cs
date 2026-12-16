namespace PeakMediaRemoteMcpServer.Configuration;

/// <summary>
/// The <c>ForwardedHeaders</c> section. With <see cref="Enabled"/> true the gateway trusts
/// <c>X-Forwarded-For</c>, <c>X-Forwarded-Proto</c> and <c>X-Forwarded-Host</c> from the TLS-terminating
/// proxy in front of it, and takes its published address (<see cref="PublicOrigin"/>) from the forwarded
/// request. Off by default: the headers are then ignored and cannot be spoofed. Turn it on only when the
/// proxy is the only thing that can reach the gateway.
/// </summary>
public sealed class ForwardedHeadersSettings
{
    public const string SectionName = "ForwardedHeaders";

    public bool Enabled { get; set; }
}

// Starts Blazor (App.razor loads blazor.web.js with autostart="false") with the dashboard's live connection on
// WebSockets only: no negotiate request, no long polling or server-sent events, so a load balancer needs no
// sticky sessions. When the connection drops, the Connection lost banner (#components-reconnect-modal in
// MainLayout) shows; once the gateway answers again the page reloads on the same screen.
(function () {
    "use strict";

    var bannerId = "components-reconnect-modal";
    var retryEveryMs = 1000;
    var pollEveryMs = 2000;
    var polling = false;

    function reload() {
        location.reload();
    }

    // After Blazor's own retries run out ("failed"), keep asking until the gateway answers, then reload. The
    // banner stays up meanwhile (app.css shows it for the failed state).
    function pollUntilAnswered() {
        if (polling) {
            return;
        }

        polling = true;
        var attempt = function () {
            Promise.resolve()
                .then(function () { return window.Blazor.reconnect(); })
                .then(function (resumed) {
                    if (resumed) {
                        polling = false;
                        return;
                    }

                    // The gateway answered but this page's circuit is gone (a restart): load the page afresh.
                    reload();
                })
                .catch(function () {
                    setTimeout(attempt, pollEveryMs);
                });
        };
        setTimeout(attempt, pollEveryMs);
    }

    function onStateChanged(event) {
        var state = event.detail && event.detail.state;
        if (state === "rejected") {
            // The gateway is back and no longer holds this page's circuit (it restarted).
            reload();
        } else if (state === "failed") {
            pollUntilAnswered();
        }
    }

    function watchBanner() {
        var banner = document.getElementById(bannerId);
        if (banner && !banner.dataset.reconnectWatched) {
            banner.dataset.reconnectWatched = "true";
            banner.addEventListener("components-reconnect-state-changed", onStateChanged);
        }
    }

    // The banner is part of the interactive layout, so it can appear after start-up (and again after an
    // enhanced navigation); watch for it rather than looking once.
    new MutationObserver(watchBanner).observe(document.documentElement, { childList: true, subtree: true });
    watchBanner();

    window.Blazor.start({
        circuit: {
            configureSignalR: function (builder) {
                builder.withUrl("_blazor", { skipNegotiation: true, transport: 1 /* HttpTransportType.WebSockets */ });
            },
            reconnectionOptions: {
                // About two minutes of 1 s retries catches an ordinary restart without the person acting.
                maxRetries: 120,
                retryIntervalMilliseconds: retryEveryMs
            }
        }
    });
})();

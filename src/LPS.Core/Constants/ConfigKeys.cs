namespace LPS.Core.Constants
{
    public static class ConfigKeys
    {
        public static readonly string IsFeatureFlagUp = "IsFeatureFlagUp";
        public static readonly string LaunchDarklyKey = "LaunchDarklyKey";

        public static string EversourceCdnUrl = "Acme.EversourceCdnUrl";
        public static string MainCssCdnUrlPath = "MainCssCdnUrlPath";

        public const string YoutubeAPIKey = "api-key-youtube";

        public const string OktaClientId = "Acme.OktaSPAClientId";
        public const string OktaIssuer = "Acme.OktaSPAIssuer";
        public const string LaunchDarklyClientKey = "LaunchDarklyClientKey";

        /// <summary>
        /// App Insights instrumentation key, shared be the Telemetry client and the
        /// SF AI client.
        /// </summary>
        public static string AppInsightsInstrumentationKey = "APPINSIGHTS_INSTRUMENTATIONKEY";
        public static string AppInsightsSfLoggingEnabled = "APPINSIGHTS_ENABLESITEFINITYLOGGING";
        public static string AppInsightsConnectionString = "APPINSIGHTS_CONNECTIONSTRING";

        public static string KubraLogoutUrl = "KubraDomain";

        public const string DebugWait = "DEBUG_WAIT";
        public const string GlobalInitWait = "GLOBAL_INIT_WAIT";
    }
}

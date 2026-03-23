namespace WKDPlatformService.QueuingService.Models
{
    public class QueuingSessions
    {
        private static string WKDVidPltAnalytics = "PLS-WKDVidPlt-AnalyticsTelemetry-Queue";
        private static string WKDVidPltReadWrite = "PLS-WKDVidPlt-ReadWrite-Queue";


        public static ICollection<string> Name => new List<string> { QueuingSessions.WKDVidPltAnalytics, QueuingSessions.WKDVidPltReadWrite };
    }
}

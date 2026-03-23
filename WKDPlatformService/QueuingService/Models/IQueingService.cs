namespace WKDPlatformService.QueuingService.Models
{
    public interface IQueingService
    {
        public Tuple<string, string> DesignateSession(string name);
    }
}

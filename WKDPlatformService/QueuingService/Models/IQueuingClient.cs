using Apache.NMS;

namespace WKDPlatformService.QueuingService.Models
{
    public interface IQueuingClient
    {
        public string Session { get; }
        public int Pos { get; }
        public string CreationTime { get;  }
        public Apache.NMS.ISession pen { get; set; }

        public ITextMessage HandleMsg(string? msg);
        public  void Terminate();
    }
}

using Apache.NMS;
using WKDPlatformService.QueuingService.Models;

namespace WKDPlatformService.QueuingService.Utilities
{
    public class QueuingServiceProducer: IQueuingClient 
    {
        public string Session { get; set;  }
        public int Pos { get; set;}
        public string CreationTime { get; set; }
        public Apache.NMS.ISession pen { get; set; }

        public IMessageProducer self { get; set; }

        public ITextMessage HandleMsg(string msg)
        {
            if (self == null && !String.IsNullOrEmpty(msg))
            {
                IDestination destination = pen.GetQueue(msg);
                self = pen.CreateProducer(destination);
                self.DeliveryMode = MsgDeliveryMode.Persistent;

                return self.CreateTextMessage($"MessageProducer has been successfully created at  session: {Session}  ~  position:  {Pos} ");
            }
            else if (self != null && !String.IsNullOrEmpty(msg)) { 
                ITextMessage textMsg = pen.CreateTextMessage(msg);
                self.Send(textMsg);
                return textMsg;
            }
            else throw new Exception("Message is empty, message can't be queued. ");
        }

        public void Terminate()
        {
            if (self != null)
            {
                self.Close();
                self.Dispose();
            }

            GC.Collect();
        }

    }
}

using Apache.NMS;
using WKDPlatformService.QueuingService.Models;

namespace WKDPlatformService.QueuingService.Utilities
{
    public class QueuingServiceConsumer: IQueuingClient
    {
        public string Session { get; set;  }
        public int Pos { get; set;}
        public string CreationTime { get; set;}
        public Apache.NMS.ISession pen { get; set; }

        public IMessageConsumer self { get; set; }

        public ITextMessage HandleMsg(string msg = null)
        {
            if (self == null && !String.IsNullOrEmpty(msg))
            {
                IDestination destination = pen.GetQueue(msg);
                self = pen.CreateConsumer(destination);

                if (pen != null && self != null)
                {
                    IMessage textMsg = self.Receive();
                    Console.WriteLine($"\n \n \n Consumer received msg:  {textMsg}. \n \n session:  {destination} \n \n position:  {Pos} \n \n ");
                }

                return pen.CreateTextMessage($"MessageConsumer has been successfully created at  session: {Session}  ~  position:  {Pos} ");
            }
            else throw new Exception("Session was empty, can't recive messages with no brokers.");
        }

        public void Terminate()
        {
            if(self != null)
            {
                self.Close();
                self.Dispose();
            }

            GC.Collect();
        }
    }
}

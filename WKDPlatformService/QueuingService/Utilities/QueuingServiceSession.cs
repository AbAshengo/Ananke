using Apache.NMS;
using Apache.NMS.ActiveMQ.Commands;
using WKDPlatformService.QueuingService.Models;

namespace WKDPlatformService.QueuingService.Utilities;

public class QueuingServiceSession<ISession>: IQueingService
{
    public static readonly List<string> ActiveSessions = new List<string>();

    private Apache.NMS.ISession self;

    public readonly string SessionId;
    public readonly string designation;
    public readonly string creationTime;
    public List<QueuingServiceProducer> producers { get; }

    public List<QueuingServiceConsumer> consumers { get; }

    public QueuingServiceSession(Apache.NMS.ISession sessionObj, string sessionName = null)
    {
        var (sessionUID, time) = DesignateSession(sessionName);

        SessionId = sessionUID;
        designation = sessionName;
        creationTime = time;

        producers = new List<QueuingServiceProducer>();
        consumers = new List<QueuingServiceConsumer>();

        self = sessionObj;
    }

    public Tuple<string, string> DesignateSession(string sessionName = null)
    {
        try
        {
            List<string> SessionNames = QueuingSessions.Name.ToList();
            Guid sessionGuid = Guid.NewGuid();
            string time = DateTime.UtcNow.ToString("o");

            if (!String.IsNullOrEmpty(sessionName) && SessionNames.Any() && SessionNames.Contains(sessionName))
            {
                if (!ActiveSessions.Contains(sessionName))
                {
                    ActiveSessions.Add(sessionName);
                }

                return Tuple.Create(sessionGuid.ToString(), time);
            }
            else throw new Exception($"Session name must be one of the following: {string.Join(", ", SessionNames)}");
        }
        catch(Exception ex)
        {
            throw ex;
        }
    }

    public void JoinProducer(QueuingServiceProducer producer)
    {
        try
        {
            producer.Session = designation;
            producer.Pos = producers.Count;
            producer.CreationTime = DateTime.UtcNow.ToString("o");
            producer.pen = self;

            producers.Add(producer);

            producer.HandleMsg(designation);

            // Thread.Sleep(3000);

            // producer.HandleMsg("sending test msg");
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public void JoinConsumer(QueuingServiceConsumer consumer)
    {
        try{
            consumer.Session = designation;
            consumer.Pos = consumers.Count;
            consumer.CreationTime = DateTime.UtcNow.ToString("o");
            consumer.pen = self;

            consumers.Add(consumer);

            consumer.HandleMsg(designation);
        }
        catch(Exception ex){
            throw ex;
        }
    }

    public Dictionary<string, object> snapshot()
    {
        return new Dictionary<string, object>
        {
            {"SessionId", SessionId},
            {"Designation", designation},
            {"CreationTime", creationTime},
            {"Producers", producers.Select(p => new Dictionary<string, object>{ { "count", producers.Count}, { "sessionId", p.Session }, { "position", p.Pos }, { "creationTime", p.CreationTime }, { "delivaryMode", p.self.DeliveryMode }, { "RequestTimeout", p.self.RequestTimeout }, { "DeliveryDelay", p.self.DeliveryDelay } } ).ToList()},
            {"Consumers", consumers.Select(c => new Dictionary<string, object>{ { "count", consumers.Count }, { "sessionId", c.Session }, { "position", c.Pos }, { "creationTime", c.CreationTime } } ).ToList()}
        };
    }

    public void kill()
    {
        try
        {
            if (producers.Any())
            {
                foreach (QueuingServiceProducer producer in producers)
                {
                    producer.Terminate();
                }
            }

            if (consumers.Any())
            {
                foreach (QueuingServiceConsumer consumer in consumers)
                {
                    consumer.Terminate();
                }
            }

            self.Close();
            self.Dispose();
        }
        catch(Exception ex)
        {
            throw new Exception($"Failed to kill session {designation}. Error: {ex.Message}");
        }
    }
}

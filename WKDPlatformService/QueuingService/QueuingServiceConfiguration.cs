using System;
using Apache.NMS;
using Apache.NMS.ActiveMQ;
using WKDPlatformService.QueuingService.Models;
using WKDPlatformService.QueuingService.Utilities;

namespace WKDPlatformService.QueuingService
{
	public class QueuingServiceConfiguration
	{

		public IConnection mqConn { get; }
        public static Dictionary<string, QueuingServiceSession<Apache.NMS.ISession>> SessionMap = new Dictionary<string, QueuingServiceSession<Apache.NMS.ISession>>();


        public QueuingServiceConfiguration()
		{
            var connstr = Environment.GetEnvironmentVariable("ACTIVEMQ_CONN_STRING");
            ConnectionFactory queueConnBuilder = new Apache.NMS.ActiveMQ.ConnectionFactory("activemq:" + connstr);
			mqConn = queueConnBuilder.CreateConnection();

            start();
        }
        
		private void start()
		{
            try
            {
                if (mqConn != null)
                {
                    mqConn.Start();

                    if (mqConn.IsStarted)
                    {
                        foreach (string sessionDesignation in QueuingSessions.Name)
                        {
                            if (!SessionMap.ContainsKey(sessionDesignation))
                            {
                                Apache.NMS.ISession newActiveMQSession = mqConn.CreateSession(AcknowledgementMode.AutoAcknowledge);
                                QueuingServiceSession<Apache.NMS.ISession> qSession = new QueuingServiceSession<Apache.NMS.ISession>(newActiveMQSession, sessionDesignation);
                                SessionMap.Add(sessionDesignation, qSession);
                            }
                        }
                    }

                }
            }
            catch(Exception ex)
            {
                throw new Exception($"Failed to start Queuing Service. Error: {ex.Message}");
            }
        }

		public bool KillSession(string sessionDesignation)
        {
            try
            {
                if (SessionMap.ContainsKey(sessionDesignation) && SessionMap[sessionDesignation] != null)
                {
                    SessionMap[sessionDesignation].kill();

                    if (SessionMap[sessionDesignation].producers.Any())
                    {
                        foreach (QueuingServiceProducer producer in SessionMap[sessionDesignation].producers)
                        {
                            producer.Terminate();
                        }
                    }

                    if (SessionMap[sessionDesignation].consumers.Any())
                    {
                        foreach (QueuingServiceConsumer consumer in SessionMap[sessionDesignation].consumers)
                        {
                            consumer.Terminate();
                        }
                    }

                    SessionMap.Remove(sessionDesignation);
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WKDPlatformService.QueuingService;
using WKDPlatformService.QueuingService.Models;
using WKDPlatformService.QueuingService.Utilities;

namespace WKDPlatformService.BaseAPIs
{
    [ApiController]
    [Route("api/[controller]")]
    public class DescriptionController: ControllerBase
    {
        [HttpGet]
        public string Get()
        {
            return "WKDPlatformService is a service that provides a platform for WKD (Web Key Directory) operations. It allows users to manage their WKD keys and perform various operations related to WKD.";
        }

        [HttpPost]
        public string Post()
        {
            QueuingServiceConfiguration queuingServiceConfiguration = new QueuingServiceConfiguration();
            
            QueuingServiceProducer producer = new QueuingServiceProducer();
            QueuingServiceConsumer consumer = new QueuingServiceConsumer();
            
            Dictionary<string, QueuingServiceSession<Apache.NMS.ISession>> sess1 = QueuingServiceConfiguration.SessionMap;
            
            QueuingServiceConfiguration.SessionMap[QueuingSessions.Name.First()].JoinProducer(producer);
            QueuingServiceConfiguration.SessionMap[QueuingSessions.Name.First()].JoinConsumer(consumer);

            producer.HandleMsg("Test Message");



            return JsonSerializer.Serialize(new Dictionary<string, string>{ });
        }
    }
}

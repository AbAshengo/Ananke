using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WKDPlatformService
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
    }
}

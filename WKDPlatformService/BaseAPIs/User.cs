using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WKDPlatformService.CRUD;
using WKDPlatformService.Models;

namespace WKDPlatformService.BaseAPIs
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController: ControllerBase
    {
        [HttpGet]
        public string Get()
        {
            Console.WriteLine($"\n \n conn string:       {Environment.GetEnvironmentVariable("CONN_STRING")} \n \n");
            PgEntity dbContext = HttpContext.RequestServices.GetService<PgEntity>()!;
            AuthUser usr = dbContext.AuthUser.FirstOrDefault();
            return usr != null ? JsonSerializer.Serialize<AuthUser>(usr) : "User not found";
        }
    }
}

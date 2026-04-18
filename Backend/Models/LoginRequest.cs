// LoginRequest.cs
using AQIP_WebAPI.Models;
namespace AQIP_WebAPI.Models
{
    public class LoginRequest
    {
        public string username { get; set; }
        public string password { get; set; }
        public string department { get; set; }
    }
}

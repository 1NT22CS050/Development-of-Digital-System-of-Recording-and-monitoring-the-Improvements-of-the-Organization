// User.cs
using System.ComponentModel.DataAnnotations;

namespace AQIP_WebAPI.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }   // ONLY primary key

        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string Department { get; set; }

        [Required]
        public string Role { get; set; } // USER / APPROVER / MASTER
    }
}



using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APICom.Model
{
    public class Register
    {
        public string Username { get; set; }
        public string Email { get; set; }
       
        public string Password { get; set; }
        public string Role { get; set; }
        public string? Address1 { get; set; } = string.Empty;
        public string? IdDevice { get; set; } = string.Empty;
        public string? ContentType { get; set; } = string.Empty;
        public string? FileContent { get; set; } = string.Empty;
        public byte[]? ProfilePicture { get; set; }
        public DateTime? DateNais { get; set; }
        //public string Address2 { get; set; }
        //public string City { get; set; }
        // public string State { get; set; }
        // public string Landmark { get; set; }
        // public string Pin { get; set; }
        //  public string CountryCode { get; set; }
    }
}

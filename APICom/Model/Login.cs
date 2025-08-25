using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APICom.Model
{
    public class Login
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string IdDevice { get; set; }
        public int VersionApp { get; set; }
    }
}

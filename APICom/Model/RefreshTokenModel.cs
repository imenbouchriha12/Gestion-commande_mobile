using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace APICom.Model
{
    public class RefreshTokenModel
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public DateTime? Expiration { get; set; }
    }
}

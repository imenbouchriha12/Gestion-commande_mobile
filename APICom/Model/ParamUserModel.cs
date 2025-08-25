using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace APICom.Model
{
    [DataContract]
    public class ParamUserModel
    {
        


        [DataMember(Name = "Matricule")]
        public string Matricule { get; set; }

        
        [DataMember(Name = "Username")]
        public string Username { get; set; }

        [DataMember(Name = "Email")]
        public string Email { get; set; }
          
              
        [DataMember(Name = "DateNais")]
        public DateTime DateNais { get; set; }
    }
}

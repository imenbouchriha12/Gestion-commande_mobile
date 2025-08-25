using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppM.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public string UserId { get; set; }  // Identifiant de l'utilisateur
        public List<Product> CartItems { get; set; } = new List<Product>();
    }

}

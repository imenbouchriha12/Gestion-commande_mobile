using APICom.Model;
using System.Collections.Generic;

namespace APICom.Model
{
    public class Cart
    {
        public int Id { get; set; }
        public string UserId { get; set; } // Association avec un utilisateur
        public List<Product> CartItems { get; set; } = new List<Product>(); // Liste des produits dans le panier
    }

}

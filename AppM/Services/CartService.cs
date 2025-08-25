using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using AppM.Models;

namespace AppM.Services
{
    public class CartService
    {
        private readonly HttpClient _httpClient;

        public CartService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Méthode pour récupérer les éléments du panier
public async Task<List<Product>> GetCartAsync()
{
    try
    {
        var token = await SecureStorage.GetAsync("auth_token");

        if (string.IsNullOrEmpty(token))
        {
            throw new Exception("Token non valide ou expiré");
        }

        System.Diagnostics.Debug.WriteLine($"Token récupéré : {token}");

        _httpClient.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var response = await _httpClient.GetAsync("http://192.168.1.123:5005/api/Cart/GetCart");

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            var cartResponse = JsonConvert.DeserializeObject<Cart>(content);
            return cartResponse?.CartItems ?? new List<Product>();
        }
        else
        {
            throw new Exception("Erreur lors de la récupération du panier : " + response.StatusCode);
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"Erreur : {ex.Message}");
        throw;
    }
}


        // Méthode pour supprimer tous les éléments du panier
        public async Task ClearCartAsync()
        {
            var token = await SecureStorage.GetAsync("auth_token");

            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Token non valide ou expiré");
            }

            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            try
            {
                var response = await _httpClient.DeleteAsync("http://192.168.1.123:5005/api/Cart/clearCart");

                if (response.IsSuccessStatusCode)
                {
                    // If the response is successful, you can optionally handle any data in the response if needed.
                    var content = await response.Content.ReadAsStringAsync();
                    // You may also log or use this content if the API returns anything useful (e.g., a confirmation message).
                    System.Diagnostics.Debug.WriteLine($"Panier vidé avec succès: {content}");
                }
                else
                {
                    // If the response indicates an error, throw an exception with the error message.
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Erreur lors de la suppression du panier: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                // Optionally log the exception or show an appropriate message
                throw new Exception("Erreur réseau ou problème de connexion avec le serveur", ex);
            }
        }


        // Méthode pour retirer un élément du panier
        public async Task RemoveFromCartAsync(int productId)
        {
            var token = await SecureStorage.GetAsync("auth_token");

            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Token non valide ou expiré");
            }

            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.DeleteAsync($"http://192.168.1.123:5005/api/Cart/RemoveFromCart/{productId}");

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Erreur lors de la suppression de l'élément du panier: {errorContent}");
            }
        }
        // Méthode pour ajouter un produit au panier
        public async Task AddToCartAsync(Product product)
        {
            try
            {
                // Récupérer le token d'authentification
                var token = await SecureStorage.GetAsync("auth_token");

                if (string.IsNullOrEmpty(token))
                {
                    throw new Exception("Token non valide ou expiré");
                }

                // Ajouter le token dans les en-têtes de la requête
                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                // Convertir le produit en JSON
                var jsonProduct = JsonConvert.SerializeObject(product);

                // Créer le contenu de la requête
                var content = new StringContent(jsonProduct, System.Text.Encoding.UTF8, "application/json");

                // Appeler l'API pour ajouter le produit au panier
                var response = await _httpClient.PostAsync("http://192.168.1.123:5005/api/Cart/AddToCart", content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Erreur lors de l'ajout du produit au panier: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur : {ex.Message}");
                throw;
            }
        }

    }
}

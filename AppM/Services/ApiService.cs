using AppM.Models;
using System.Text;
using System.Text.Json;
using AppM.Helpers;
using System.Net.Http.Json;
using AppM.Views;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Maui.Storage;



namespace AppM.Services
{
    public class ApiService
    {
        public async Task<string> LoginAsync(string userName, string password,string idDevice = "1234",  int versionApp = 0)
        {
            try
            {
                // Créer un objet avec les paramètres corrects
                var user = new
                {
                    username = userName,
                    password = password,
                    idDevice = idDevice,
                    versionApp = versionApp,
                };

                string json = JsonSerializer.Serialize(user); // Fixed serialization
                StringContent data = new(json, Encoding.UTF8, "application/json");
                var url = Canstants.BaseApiAddress + "Account/api/Account/Login";
                var client = new HttpClient();
                var response = await client.PostAsync(url, data);
                var content = await response.Content.ReadAsStringAsync();

                var jwtDynamic = JsonSerializer.Deserialize<JsonDocument>(content); // Changed deserialization
                if (response.IsSuccessStatusCode)
                {
                    var accessToken = jwtDynamic.RootElement.GetProperty("token").GetString(); // Access token extraction
                    var accessTokenExpiration = jwtDynamic.RootElement.GetProperty("expiration").GetDateTime(); // Expiration extraction
                    Settings.AccessTokenExpirationDate = accessTokenExpiration;
                    Settings.Role = jwtDynamic.RootElement.GetProperty("role").GetString(); // Role extraction
                    await SecureStorage.SetAsync("auth_token", accessToken);

                    return accessToken;
                }
                else
                {
                    // Log the response details to understand the issue
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error response: {response.StatusCode}, Content: {errorContent}");
                    return null;
                }

              
            }
            catch (Exception ex)
            {
                // Handle or log the exception
                throw new Exception("An error occurred during login", ex);
            }
        }

        public async Task<bool> AddProductAsync(object product)
        {
            try
            {
                var json = JsonSerializer.Serialize(product);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                using var client = new HttpClient();
                var response = await client.PostAsync(Canstants.BaseApiAddress + "api/Product", content);

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }


        
        public async Task<List<Product>> GetProductsAsync()
        {
            try
            {
                using var client = new HttpClient(); // Assurez-vous que HttpClient est bien disposé
                var response = await client.GetAsync(Canstants.BaseApiAddress+"api/Product");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();

                    // Vérifier le contenu pour déboguer si nécessaire
                    System.Diagnostics.Debug.WriteLine(content);

                    // Désérialisation avec prise en charge de la casse des noms de propriétés
                    var products = JsonSerializer.Deserialize<List<Product>>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return products ?? new List<Product>();
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Error: {response.StatusCode}, {await response.Content.ReadAsStringAsync()}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Exception: {ex.Message}");
            }

            return new List<Product>(); // Retourne une liste vide en cas d'erreur
        }
        public async Task<bool> DeleteProductAsync(int productId)
        {
            try
            {
                using var client = new HttpClient();
                var response = await client.DeleteAsync($"{Canstants.BaseApiAddress}api/Product/{productId}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateProductAsync(Product product)
        {
            try
            {
                using var client = new HttpClient();

                var response = await client.PutAsJsonAsync(Canstants.BaseApiAddress + "api/Product/" + product.Id, product);

                // Si la réponse est réussie (code 200)
                if (response.IsSuccessStatusCode)
                {
                    return true;  // Produit mis à jour avec succès
                }

                // Si la mise à jour échoue
                return false;
            }
            catch (Exception ex)
            {
                // Gérer l'erreur ici
                Console.WriteLine($"Error updating product: {ex.Message}");
                return false;  // Retourner false en cas d'erreur
            }
        }




        public async Task LogoutAsync()
        {
            try
            {
                // Effacer les préférences locales (jeton, ID utilisateur, etc.)
                Preferences.Remove("auth_token");
                Preferences.Remove("user_id");
                Preferences.Remove("user_name");

                // Optionnel : appeler une API pour invalider la session côté serveur
                // await _apiService.InvalidateSessionAsync();

                // Afficher un message de confirmation de déconnexion
                await App.Current.MainPage.DisplayAlert("Déconnexion", "Vous avez été déconnecté avec succès.", "OK");

                // Réinitialiser la page principale vers la page de connexion
                Application.Current.MainPage = new NavigationPage(new Login()); // Assurez-vous que LoginPage est correctement défini
            }
            catch (Exception ex)
            {
                // Gérer les erreurs et afficher un message d'erreur convivial
                await App.Current.MainPage.DisplayAlert("Erreur", $"Une erreur est survenue lors de la déconnexion. Veuillez réessayer.\nDétails : {ex.Message}", "OK");
            }
        }


        /*   public async Task<bool> RegisterAsync(Register registerData)
           {
               try
               {
                   // Sérialiser les données d'inscription
                   var json = JsonSerializer.Serialize(registerData);
                   var content = new StringContent(json, Encoding.UTF8, "application/json");

                   using var client = new HttpClient();
                   var response = await client.PostAsync(Canstants.BaseApiAddress + "api/Account/RegisterV3", content);

                   if (response.IsSuccessStatusCode)
                   {
                       return true; // Inscription réussie
                   }

                   var errorContent = await response.Content.ReadAsStringAsync();
                   Console.WriteLine($"Error during registration: {errorContent}");
                   return false; // Échec de l'inscription
               }
               catch (Exception ex)
               {
                   Console.WriteLine($"Exception during registration: {ex.Message}");
                   return false; // Erreur de communication avec l'API
               }
           }*/

        public async Task<string> RegisterAsync(Models.Register registerData)
        {
            using var client = new HttpClient();

            var json = JsonSerializer.Serialize(registerData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(Canstants.BaseApiAddress + "api/Account/registerv3", content);

            if (response.IsSuccessStatusCode)
            {
                return "User registered successfully!";
            }
            else
            {
                var errorResponse = await response.Content.ReadAsStringAsync();
                return $"Error: {errorResponse}";
            }
        }






    }



}


using Microsoft.Maui.Controls;
using AppM.Services;
using Microsoft.Maui.Controls;
using AppM.ViewModels;
namespace AppM.Views
{
    public partial class Login : ContentPage
    {
        public Login()
        {
            InitializeComponent();
        }

        private async void OnLoginButtonClicked(object sender, EventArgs e)
        {
            string userName = userNameEntry.Text; // Récupère l'email
            string password = PasswordEntry.Text; // Récupère le mot de passe

            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password))
            {
                await DisplayAlert("Erreur", "Veuillez remplir tous les champs.", "OK");
                return;
            }

            // Appeler ApiService pour vérifier les informations de connexion
            var apiService = new ApiService();
            string loginResult = await apiService.LoginAsync(userName, password);
            bool isSuccess = !string.IsNullOrEmpty(loginResult);

            if (isSuccess)
            {
                await DisplayAlert("Succès", "Connexion réussie", "OK");

                // Vérifier le nom d'utilisateur pour déterminer la page de navigation
                if (userName == "admin1234")
                {
                    await Navigation.PushAsync(new ProductsPage());
                }
                else
                {
                    await Navigation.PushAsync(new ProductClient()); // Remplacez ProductClientPage par le nom exact de votre classe
                }
            }
            else
            {
                await DisplayAlert("Erreur", "Email ou mot de passe incorrect.", "OK");
            }
        }
        private async void OnRegisterButtonClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Register()); // Remplacez ProductClientPage par le nom exact de votre classe


        }

    }
}
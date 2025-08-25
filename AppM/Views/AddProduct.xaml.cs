using Microsoft.Maui.Controls;
using AppM.Services;
using System;
namespace AppM.Views
{
    public partial class AddProduct : ContentPage
    {
        public AddProduct()
        {
            InitializeComponent();
        }

        private async void OnAddProductClicked(object sender, EventArgs e)
        {
            var name = nameEntry.Text;
            var description = descriptionEntry.Text;
            var price = decimal.Parse(priceEntry.Text);
            var quantity = int.Parse(quantityEntry.Text);

            var product = new
            {
                Name = name,
                Description = description,
                Price = price,
                Quantity = quantity
            };

            var apiService = new ApiService();
            var result = await apiService.AddProductAsync(product);

            if  (result)
            {
                await DisplayAlert("Success", "Product added successfully", "OK");
                await Navigation.PopAsync(); // Ferme la page AddProduct et revient à la liste des produits

            }
            else
                await DisplayAlert("Error", "Failed to add product", "OK");
        }
        // Logout method to handle the logout process
        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            var apiService = new ApiService(); // Créez une instance de votre ApiService (ou utilisez l'injection de dépendances)
            await apiService.LogoutAsync();
        }

    }
}

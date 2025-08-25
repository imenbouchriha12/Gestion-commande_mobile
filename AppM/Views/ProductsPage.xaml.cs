using AppM.Models;
using AppM.Services;
using AppM.ViewModels;
using AppM.Views;
using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;

namespace AppM.Views
{
    public partial class ProductsPage : ContentPage
    {
        private readonly ProductViewModel _viewModel;



        public ProductsPage()
        {
            InitializeComponent(); // Toujours appeler cette méthode pour initialiser les composants de la vue

            _viewModel = new ProductViewModel();
            BindingContext = _viewModel; // Définir le contexte de liaison à la vue
        }

        // Méthode appelée lorsque la page devient visible
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadProductsAsync(); // Charger les produits lorsque la page apparaît
        }

        // Méthode pour charger les produits depuis le ViewModel
        private async Task LoadProductsAsync()
        {
            try
            {
                await _viewModel.LoadProductsAsync(); // Appel au ViewModel pour charger les produits
            }
            catch (Exception ex)
            {
                // Gestion des erreurs
                await DisplayAlert("Erreur", $"Une erreur est survenue : {ex.Message}", "OK");
            }
        }

        // Lorsque l'utilisateur clique sur "Ajouter"
        private async void OnAddProductClicked(object sender, EventArgs e)
        {
            // Naviguer vers la page d'ajout de produit
            await Navigation.PushAsync(new AddProduct());
        }

        // Supprimer un produit
        private async void OnDeleteProductClicked(object sender, EventArgs e)
        {
            var productId = (int)((Button)sender).CommandParameter;

            bool confirmed = await DisplayAlert("Confirmation", "Are you sure you want to delete this product?", "Yes", "No");

            if (confirmed)
            {
                // Appeler la méthode de suppression dans le ViewModel
                var isDeleted = await _viewModel.DeleteProductAsync(productId);
                if (isDeleted)
                {
                    await DisplayAlert("Success", "Product deleted successfully.", "OK");
                    await _viewModel.LoadProductsAsync(); // Recharger les produits
                }
                else
                {
                    await DisplayAlert("Error", "Failed to delete product.", "OK");
                }
            }
        }

        // Édition d'un produit
        private async void OnEditProductClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is Product product)
            {
                // Naviguer vers la page de modification
                await Navigation.PushAsync(new EditProductPage
                {
                    BindingContext = new EditProductViewModel(new Product
                    {
                        Id = product.Id,
                        Name = product.Name,
                        Description = product.Description,
                        Price = product.Price,
                        Quantity = product.Quantity
                    })
                });
            }
        }

        // Logout method to handle the logout process
        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            var apiService = new ApiService(); // Créez une instance de votre ApiService (ou utilisez l'injection de dépendances)
            await apiService.LogoutAsync();
        }


    }
}


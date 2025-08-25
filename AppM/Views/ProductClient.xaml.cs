using AppM.Models;
using AppM.Services;
using AppM.ViewModels;

namespace AppM.Views;

public partial class ProductClient : ContentPage
{
    private readonly ProductViewModel _viewModel;
    private readonly ApiService _apiService;
    private readonly CartService _cartService;



    public ProductClient()
    {
        InitializeComponent();
        _viewModel = new ProductViewModel();
        _cartService = new CartService(new HttpClient());  // Initialiser le CartService
        BindingContext = _viewModel;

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

    // Logout method to handle the logout process
    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        var apiService = new ApiService(); // Créez une instance de votre ApiService (ou utilisez l'injection de dépendances)
        await apiService.LogoutAsync();
    }

    private async void OnCardClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CardPage());
    }
    private async void OnAddToCardClicked(object sender, EventArgs e)
    {
        // Vérifiez si le sender est un bouton et récupérez son BindingContext (le produit)
        if (sender is Button button && button.BindingContext is Product product)
        {
            try
            {
                // Ajoutez le produit au panier via le service CartServicee
                await _cartService.AddToCartAsync(product);

                // Affichez un message de succès
                await DisplayAlert("Succès", "Produit ajouté au panier.", "OK");
            }
            catch (Exception ex)
            {
                // Affichez un message d'erreur en cas d'échec
                await DisplayAlert("Erreur", $"Erreur : {ex.Message}", "OK");
            }
        }
    }





}

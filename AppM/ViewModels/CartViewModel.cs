using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using AppM.Models;
using AppM.Services;

namespace AppM.ViewModels
{
    public class CartViewModel : BaseViewModel
    {
        private readonly CartService _cartService;
        private ObservableCollection<Product> _cartItems;
        private string _message;

        public ObservableCollection<Product> CartItems
        {
            get => _cartItems;
            set => SetProperty(ref _cartItems, value);
        }

        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        public ICommand LoadCartCommand { get; }
        public ICommand RemoveFromCartCommand { get; }
        public ICommand ClearCartCommand { get; }

        public CartViewModel(CartService cartService)
        {
            _cartService = cartService;
            CartItems = new ObservableCollection<Product>();

            // Commandes
            LoadCartCommand = new Command(async () => await LoadCartAsync());
            RemoveFromCartCommand = new Command<int>(async (productId) => await RemoveFromCartAsync(productId));
            ClearCartCommand = new Command(async () => await ClearCartAsync());

            // Charger le panier au démarrage
            LoadCartAsync();
        }

        // Charger le panier
        public async Task LoadCartAsync()
        {
            IsBusy = true;
            Message = string.Empty;

            try
            {
                var products = await _cartService.GetCartAsync();
                CartItems.Clear();
                foreach (var product in products)
                {
                    CartItems.Add(product);
                }

                if (CartItems.Count == 0)
                {
                    Message = "Votre panier est vide.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Erreur: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Retirer un produit du panier
        public async Task RemoveFromCartAsync(int productId)
        {
            IsBusy = true;

            try
            {
                await _cartService.RemoveFromCartAsync(productId);
                var productToRemove = CartItems.FirstOrDefault(p => p.Id == productId);
                if (productToRemove != null)
                {
                    CartItems.Remove(productToRemove);
                }

                Message = "Produit retiré du panier avec succès.";
            }
            catch (Exception ex)
            {
                Message = $"Erreur: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Vider le panier
        public async Task ClearCartAsync()
        {
            IsBusy = true;

            try
            {
                await _cartService.ClearCartAsync();
                CartItems.Clear();
                Message = "Votre panier a été vidé.";
            }
            catch (Exception ex)
            {
                Message = $"Erreur: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}

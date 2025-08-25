using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using AppM.Models;
using AppM.Services;

namespace AppM.ViewModels
{
    public class ProductViewModel : INotifyPropertyChanged
    {

        private readonly ApiService _apiServices = new ApiService();
        private ObservableCollection<ProductViewModelItem> _products;
        private string _productName;
        private string _productDescription;
        private int _productPrice;  // Changer en int pour correspondre au type réel
        private int _productQuantity;
        private string _message;
        private bool _isBusy;

        public ObservableCollection<ProductViewModelItem> Products
        {
            get => _products;
            set
            {
                if (_products != value)
                {
                    _products = value;
                    OnPropertyChanged(nameof(Products));
                }
            }
        }

        public string ProductName
        {
            get => _productName;
            set
            {
                if (_productName != value)
                {
                    _productName = value;
                    OnPropertyChanged(nameof(ProductName));
                }
            }
        }

        public string ProductDescription
        {
            get => _productDescription;
            set
            {
                if (_productDescription != value)
                {
                    _productDescription = value;
                    OnPropertyChanged(nameof(ProductDescription));
                }
            }
        }

        public int ProductPrice
        {
            get => _productPrice;
            set
            {
                if (_productPrice != value)
                {
                    _productPrice = value;
                    OnPropertyChanged(nameof(ProductPrice));
                }
            }
        }

        public int ProductQuantity
        {
            get => _productQuantity;
            set
            {
                if (_productQuantity != value)
                {
                    _productQuantity = value;
                    OnPropertyChanged(nameof(ProductQuantity));
                }
            }
        }

        public string Message
        {
            get => _message;
            set
            {
                if (_message != value)
                {
                    _message = value;
                    OnPropertyChanged(nameof(Message));
                }
            }
        }

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (_isBusy != value)
                {
                    _isBusy = value;
                    OnPropertyChanged(nameof(IsBusy));
                }
            }
        }

        public ICommand LoadProductsCommand => new Command(async () => await LoadProductsAsync());
        public ICommand AddProductCommand => new Command(async () => await AddProductAsync());


        public ProductViewModel()
        {
            Products = new ObservableCollection<ProductViewModelItem>();
            // Charger les produits au démarrage
            LoadProductsAsync();
        }

        public async Task LoadProductsAsync()
        {
            try
            {
                IsBusy = true;
                Message = string.Empty;

                var products = await _apiServices.GetProductsAsync();
                Products.Clear();
                foreach (var product in products)
                {
                    Products.Add(new ProductViewModelItem
                    {
                        Id = product.Id,
                        Name = product.Name,
                        Description = product.Description,
                        Price = product.Price,  // Assurez-vous que le type correspond
                        Quantity = product.Quantity
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                Message = "An error occurred while loading products.";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task AddProductAsync()
        {
            try
            {
                IsBusy = true;
                Message = string.Empty;

                var newProduct = new
                {
                    Name = ProductName,
                    Description = ProductDescription,
                    Price = ProductPrice,  // Assurez-vous que Price est un int
                    Quantity = ProductQuantity
                };

                var isAdded = await _apiServices.AddProductAsync(newProduct);
                if (isAdded)
                {
                    Message = "Product added successfully.";
                    await LoadProductsAsync(); // Recharger les produits
                }
                else
                {
                    Message = "Failed to add product.";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                Message = "An error occurred while adding the product.";
            }
            finally
            {
                IsBusy = false;
            }
        }
       
        public async Task<bool> DeleteProductAsync(int productId)
        {
            try
            {
                var isDeleted = await _apiServices.DeleteProductAsync(productId);
                if (isDeleted)
                {
                    // Supprimer le produit de la liste
                    var productToRemove = Products.FirstOrDefault(p => p.Id == productId);
                    if (productToRemove != null)
                    {
                        Products.Remove(productToRemove);
                    }
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting product: {ex.Message}");
                return false;
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }


    public class ProductViewModelItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }  // Utiliser int ici
        public int Quantity { get; set; }
    }
}

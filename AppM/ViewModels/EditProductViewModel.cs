using System.Windows.Input;
using AppM.Models;
using AppM.Services;

namespace AppM.ViewModels
{
    public class EditProductViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;
        public Product Product { get; set; }

        public ICommand SaveCommand { get; }

        public EditProductViewModel(Product product)
        {
            _apiService = new ApiService();
            Product = product;
            SaveCommand = new Command(async () => await SaveProductAsync());
        }

        public async Task<bool> SaveProductAsync()
        {
            if (IsBusy) return false; // Retourne false si une opération est déjà en cours
            IsBusy = true;

            try
            {
                bool success = await _apiService.UpdateProductAsync(Product);

                if (success)
                {
                    await App.Current.MainPage.DisplayAlert("Succès", "Produit modifié avec succès.", "OK");
                    await App.Current.MainPage.Navigation.PopAsync(); // Retour à la liste
                    return true; // L'opération a réussi
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Erreur", "Impossible de modifier le produit.", "OK");
                    return false; // L'opération a échoué
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert("Erreur", $"Une erreur est survenue : {ex.Message}", "OK");
                return false; // Une erreur est survenue
            }
            finally
            {
                IsBusy = false;
            }
        }

    }
}

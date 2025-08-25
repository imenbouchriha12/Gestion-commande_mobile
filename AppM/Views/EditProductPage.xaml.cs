using AppM.ViewModels;

namespace AppM.Views;

public partial class EditProductPage : ContentPage
{
	public EditProductPage()
	{
		InitializeComponent();
	}
    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (BindingContext is EditProductViewModel viewModel)
        {
            bool isUpdated = await viewModel.SaveProductAsync();
            if (isUpdated)
            {
                await DisplayAlert("Succès", "Produit modifié avec succès", "OK");
                await Navigation.PopAsync(); // Retourner à la page précédente
            }
            else
            {
                await DisplayAlert("Erreur", "Impossible de modifier le produit", "OK");
            }
        }
    }
}
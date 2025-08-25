using AppM.Services;
using AppM.ViewModels;

namespace AppM.Views
{
    public partial class CardPage : ContentPage
    {
        private readonly CartViewModel _viewModel;

        public CardPage()
        {
            InitializeComponent();
            _viewModel = new CartViewModel(new CartService(new HttpClient()));
            BindingContext = _viewModel;
        }

        // This will be called when the page appears
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadCartAsync();
        }

        // Event handler for the "Remove" button
        private async void OnRemoveFromCartClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var productId = (int)button.CommandParameter; // Get product ID from CommandParameter
            await _viewModel.RemoveFromCartAsync(productId);
        }

        // Event handler for the "Clear Cart" button
        private async void OnClearCartClicked(object sender, EventArgs e)
        {
            await _viewModel.ClearCartAsync();
        }
    }
}

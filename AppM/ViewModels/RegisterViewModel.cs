using AppM.Models;
using AppM.Services;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace AppM.ViewModels
{
    public class RegisterViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _apiService;

        private string _username;
        private string _email;
        private string _password;
        private string _role;
        private string _address1;
        private string _idDevice;

        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged(nameof(Username));
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged(nameof(Email));
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
            }
        }

        public string Role
        {
            get => _role;
            set
            {
                _role = value;
                OnPropertyChanged(nameof(Role));
            }
        }

        public string Address1
        {
            get => _address1;
            set
            {
                _address1 = value;
                OnPropertyChanged(nameof(Address1));
            }
        }

        public string IdDevice
        {
            get => _idDevice;
            set
            {
                _idDevice = value;
                OnPropertyChanged(nameof(IdDevice));
            }
        }

        public ICommand RegisterCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;

        public RegisterViewModel()
        {
            _apiService = new ApiService();
            RegisterCommand = new Command(async () => await RegisterAsync());
        }

        private async Task RegisterAsync()
        {
            try
            {
                // Préparer les données pour l'API
                var registerData = new Register
                {
                    Username = Username,
                    Email = Email,
                    Password = Password,
                    Role = "",
                    Address1 = "",
                    IdDevice = "",
                    ContentType = "",
                    FileContent = "",
                    ProfilePicture = "",
                    DateNais = DateTime.Now
                };

                // Appeler l'API
                var result = await _apiService.RegisterAsync(registerData);

                if (result == "User registered successfully!")
                {
                    await Application.Current.MainPage.DisplayAlert("Success", "Registration successful!", "OK");
                    // Naviguer vers la page de connexion
                    await Application.Current.MainPage.Navigation.PushAsync(new Views.Login());
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert("Error", result, "OK");
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "An error occurred during registration. Please try again.", "OK");
            }
        }
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        }
    }
}




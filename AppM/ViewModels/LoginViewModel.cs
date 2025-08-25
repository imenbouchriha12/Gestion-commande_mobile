using AppM.Helpers;
using AppM.Services;
using System;
using System.ComponentModel;
using System.Windows.Input;
using Microsoft.Maui;

namespace AppM.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _apiServices = new ApiService();

        private string _username;
        private string _password;
       private string _idDevice;
        private string _message;
        private bool _isBusy = false;

        public string Username
        {
            get { return _username; }
            set
            {
                if (_username != value)
                {
                    _username = value;
                    OnPropertyChanged(nameof(Username));  // Utilisez 'Username' avec la première lettre majuscule
                }
            }
        }


        public string Password
        {
            get { return _password; }
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged(nameof(Password));
                }
            }
        }

       public string IDDevice
        {
            get { return _idDevice; }
            set
            {
                if (_idDevice != value)
                {
                    _idDevice = value;
                    OnPropertyChanged(nameof(IDDevice));
                }
            }
        }

        public string Message
        {
            get { return _message; }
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
            get { return _isBusy; }
            set
            {
                if (_isBusy != value)
                {
                    _isBusy = value;
                    OnPropertyChanged(nameof(IsBusy));
                }
            }
        }

        public ICommand LoginCommand
        {
            get
            {
                return new Command(async () =>
                {
                    try
                    {
                        IsBusy = true;
                        Message = string.Empty;

                        if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                        {
                            Message = "Please check your internet connection.";
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
                            {
                                Message = "All fields are required.";
                            }
                            else
                            {
                                var accessToken = await _apiServices.LoginAsync(Username, Password, IDDevice, Canstants.VersionApp);

                                if (string.IsNullOrEmpty(accessToken) || accessToken.StartsWith("Error"))
                                {
                                    Message = "Login failed: " + accessToken;
                                }
                                else
                                {
                                    // Store token and other info
                                    Settings.AccessToken = accessToken;
                                    Settings.UserName = Username;
                                    Settings.Password = Password;
                                    Settings.DeviceID = IDDevice;

                                    Message = "Welcome, " + Username;

                                    // Send messages to notify other parts of the app
                                    MessagingCenter.Send(this, Settings.TypeEtbls);
                                    MessagingCenter.Send(this, Settings.Role);

                                    // Navigate to another page
                                    await Shell.Current.GoToAsync($"//UserInfo?Matricule={Username}&Role={Settings.Role}");
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                        Message = "An error occurred during login. Please try again.";
                    }
                    finally
                    {
                        IsBusy = false;
                    }
                });
            }
        }

        public LoginViewModel()
        {
            // Initialize properties
            Username = Settings.UserName;
            Password = Settings.Password;
            IDDevice = "1234"; // Example device ID, could be dynamic
            IsBusy = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

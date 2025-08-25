using AppM.Interfaces;
using Microsoft.Maui;
using AppM.Abstract;
using AppM.Helpers;
namespace AppM.ViewModels
{
    public class ApiViewModel : BaseViewModel
    {
        public readonly ILocalNotificationsService localNotificationsService;
        private bool modeMenu1;
        private bool modeMenu2;
        private bool isAdmin;
        private bool isLogged;
        public bool ModeMenu1 { get => modeMenu1; set => SetProperty(ref modeMenu1, value); }
        public bool ModeMenu2 { get => modeMenu2; set => SetProperty(ref modeMenu2, value); }
        public bool IsAdmin { get => isAdmin; set => SetProperty(ref isAdmin, value); }
        public bool IsLogged { get => isLogged; set => SetProperty(ref isLogged, value); }

        ISharedService _SharedService;

        public ApiViewModel(ISharedService sharedService)
        {

            _SharedService = sharedService;
            MessagingCenter.Subscribe<LoginViewModel>(this, "1", (sender) =>
            {
                ModeMenu1 = true;
                ModeMenu2 = false;
            });

            MessagingCenter.Subscribe<LoginViewModel>(this, "2", (sender) =>
            {
                ModeMenu1 = false;
                ModeMenu2 = true;

            });





            MessagingCenter.Subscribe<LoginViewModel>(this, "Admin", (sender) =>
            {

                IsAdmin = true;
                IsLogged = true;

            });

            MessagingCenter.Subscribe<AppShell>(this, "Néant", (sender) =>
            {

                IsAdmin = false;
                ModeMenu1 = false;
                ModeMenu2 = false;
                IsLogged = false;

            });



        }

    }
}
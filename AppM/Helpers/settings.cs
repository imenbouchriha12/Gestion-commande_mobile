using Plugin.Settings;
using Plugin.Settings.Abstractions;
using System;
using System.Runtime;

namespace AppM.Helpers
{
    /// <summary>
    /// This is the Settings static class that can be used in your Core solution or in any
    /// of your client applications. All settings are laid out the same exact way with getters
    /// and setters.
    /// </summary>
    public static class Settings
    {
        private static ISettings AppSettings
        {
            get
            {
                return CrossSettings.Current;
            }
        }
        public static string UserName
        {
            get => AppSettings.GetValueOrDefault(nameof(UserName), string.Empty);
            set => AppSettings.AddOrUpdateValue(nameof(UserName), value);
        }
        public static string Password
        {
            get => AppSettings.GetValueOrDefault(nameof(Password), string.Empty);
            set => AppSettings.AddOrUpdateValue(nameof(Password), value);
        }
        public static string AccessToken
        {
            get => AppSettings.GetValueOrDefault(nameof(AccessToken), string.Empty);
            set => AppSettings.AddOrUpdateValue(nameof(AccessToken), value);
        }

        public static int NSes
        {
            get => AppSettings.GetValueOrDefault(nameof(NSes), 0);
            set => AppSettings.AddOrUpdateValue(nameof(NSes), value);
        }

        public static string TypeEtbls
        {
            get => AppSettings.GetValueOrDefault(nameof(TypeEtbls), string.Empty);
            set => AppSettings.AddOrUpdateValue(nameof(TypeEtbls), value);
        }

        public static DateTime AccessTokenExpirationDate
        {


            get => AppSettings.GetValueOrDefault(nameof(AccessTokenExpirationDate), DateTime.UtcNow);
            set => AppSettings.AddOrUpdateValue(nameof(AccessTokenExpirationDate), value);

        }

        public static string AliasIns
        {


            get => AppSettings.GetValueOrDefault(nameof(AliasIns), string.Empty);
            set => AppSettings.AddOrUpdateValue(nameof(AliasIns), value);

        }

        public static string DeviceID
        {
            get => AppSettings.GetValueOrDefault(nameof(DeviceID), string.Empty);
            set => AppSettings.AddOrUpdateValue(nameof(DeviceID), value);
        }
        public static string Role
        {
            get => AppSettings.GetValueOrDefault(nameof(Role), string.Empty);
            set => AppSettings.AddOrUpdateValue(nameof(Role), value);
        }
        public static string CDClasse
        {
            get => AppSettings.GetValueOrDefault(nameof(CDClasse), string.Empty);
            set => AppSettings.AddOrUpdateValue(nameof(CDClasse), value);
        }
    }
}
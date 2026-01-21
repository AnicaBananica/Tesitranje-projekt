using System.Collections.Generic;

namespace PlanIt.Resources
{
    public static class LanguageManager
    {
        public static string CurrentLanguage { get; private set; } = "HR";

        private static Dictionary<string, Dictionary<string, string>> _translations = new Dictionary<string, Dictionary<string, string>>
        {
            {
                "HR", new Dictionary<string, string>
                {
                    { "Welcome", "Dobrodošli" },
                    { "Home", "🏠  Home" },
                    { "EventArchive", "📋  Arhiva događaja" },
                    { "EventStatistics", "📊  Statistika događaja" },
                    { "Logout", "↩  Odjavi se" },
                    { "Login", "Prijava" },
                    { "Register", "Registracija" },
                    { "Username", "Korisničko ime:" },
                    { "Password", "Lozinka:" },
                    { "Email", "Email:" },
                    { "EnterUsername", "Unesi korisničko ime" },
                    { "EnterPassword", "Unesi lozinku" },
                    { "EnterEmail", "Unesi svoj email" },
                    { "LoginButton", "Prijava" },
                    { "RegisterButton", "Registracija" },
                    { "LoginError", "Molimo unesite korisničko ime i lozinku!" },
                    { "WrongCredentials", "Pogrešno korisničko ime ili lozinka!" },
                    { "UsernameExists", "Korisničko ime već postoji!" },
                    { "EmailExists", "Email adresa već postoji!" },
                    { "PasswordTooShort", "Lozinka mora imati najmanje 6 znakova!" },
                    { "EmailRequired", "Email je obavezan!" },
                    { "UsernameRequired", "Korisničko ime je obavezno!" },
                    { "RegistrationError", "Greška prilikom registracije!" },
                    { "MyEvents", "Moji događaji" },
                    { "NoEvents", "Nema kreiranih događaja" },
                    { "AddReflection", "Dodaj osvrt i fotografiju" },
                    { "AddReflectionPlaceholder", "Dodaj osvrt..." },
                    { "Save", "Spremi" },
                    { "Cancel", "Odustani" },
                    { "Delete", "Obriši" },
                    { "Edit", "Uredi" },
                    {"Add event","Dodaj novi događaj" }
                }
            },
            {
                "EN", new Dictionary<string, string>
                {
                    { "Welcome", "Welcome" },
                    { "Home", "🏠  Home" },
                    { "EventArchive", "📋  Event Archive" },
                    { "EventStatistics", "📊  Event Statistics" },
                    { "Logout", "↩  Log out" },
                    { "Login", "Login" },
                    { "Register", "Register" },
                    { "Username", "Username:" },
                    { "Password", "Password:" },
                    { "Email", "Email:" },
                    { "EnterUsername", "Enter username" },
                    { "EnterPassword", "Enter password" },
                    { "EnterEmail", "Enter your email" },
                    { "LoginButton", "Login" },
                    { "RegisterButton", "Register" },
                    { "LoginError", "Please enter username and password!" },
                    { "WrongCredentials", "Wrong username or password!" },
                    { "UsernameExists", "Username already exists!" },
                    { "EmailExists", "Email already exists!" },
                    { "PasswordTooShort", "Password must be at least 6 characters!" },
                    { "EmailRequired", "Email is required!" },
                    { "UsernameRequired", "Username is required!" },
                    { "RegistrationError", "Registration error!" },
                    { "MyEvents", "My Events" },
                    { "NoEvents", "No events created" },
                    { "AddReflection", "Add reflection and photo" },
                    { "AddReflectionPlaceholder", "Add reflection..." },
                    { "Save", "Save" },
                    { "Cancel", "Cancel" },
                    { "Delete", "Delete" },
                    { "Edit", "Edit" },
                    {"Add event","Add new event" }

                }
            }
        };

        public static void SetLanguage(string language)
        {
            if (_translations.ContainsKey(language))
            {
                CurrentLanguage = language;
            }
        }

        public static string GetString(string key)
        {
            if (_translations.ContainsKey(CurrentLanguage) &&
                _translations[CurrentLanguage].ContainsKey(key))
            {
                return _translations[CurrentLanguage][key];
            }
            return key;
        }
    }
}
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
                    { "Slogan", "Planiraj svoje događaje na jednom mjestu" },
                    { "MyEvents", "Moji događaji" },
                    { "NoEvents", "Nema kreiranih događaja" },
                    { "Search", "Pretraži..." },
                    { "NewEvent", "+ Novi događaj" },
                    { "CreateNewEvent", "Kreiraj novi događaj" },
                    { "EventName", "Naziv događaja" },
                    { "EnterEventName", "Unesi naziv" },
                    { "Date", "Datum" },
                    { "Time", "Vrijeme" },
                    { "Location", "Lokacija" },
                    { "EnterLocation", "Unesi lokaciju" },
                    { "Category", "Kategorija" },
                    { "SelectCategory", "Odaberi" },
                    { "CreateEvent", "Kreiraj događaj" },
                    { "Cancel", "Odustani" },
                    { "Save", "Spremi" },
                    { "Delete", "Obriši" },
                    { "Edit", "Uredi" },
                    { "CategoryBirthday", "Rođendan" },
                    { "CategoryParty", "Party" },
                    { "CategoryMeeting", "Sastanak" },
                    { "CategoryTrip", "Putovanje" },
                    { "CategorySport", "Sport" },
                    { "CategoryOther", "Ostalo" },
                    { "EventDetails", "Detalji događaja" },
                    { "Back", "← Natrag" },
                    { "SaveChanges", "Spremi promjene" },
                    { "DeleteEvent", "🗑️ Obriši događaj" },
                    { "ConfirmDelete", "Jeste li sigurni da želite obrisati ovaj događaj?" },
                    { "Confirm", "Potvrda" },
                    { "EventUpdated", "Događaj uspješno ažuriran!" },
                    { "EventDeleted", "Događaj uspješno obrisan!" },
                    { "Error", "Greška" },
                    { "EnterName", "Molimo unesite naziv." },
                    { "SaveError", "Greška prilikom spremanja." },
                    { "ArchivedEvents", "Arhivirani događaji" },
                    { "AddReflectionAndPhoto", "Dodaj osvrt i fotografiju" },
                    { "AddReflection", "Dodaj osvrt..." },
                    { "AddPhoto", "Dodaj fotografiju" },
                    { "Photos", "Fotografije" },
                    { "Reflection", "Osvrt" },
                    { "SaveReflection", "Spremi osvrt" },
                    { "ReflectionSaved", "Osvrt uspješno spremljen!" },
                    { "SelectPhoto", "Odaberi fotografiju" },
                    { "PhotoAdded", "Fotografija uspješno dodana!" },
                    { "Overview", "Pregled" },
                    { "ToDo", "To - Do" },
                    { "Tasks", "Dodaj zaduženja" },
                    { "GeneratePDF", "Generiraj PDF" },
                    { "SendEmail", "Pošalji E-mail" },
                    { "EventInfo", "Informacije događaja" },
                    { "Status", "Status" },
                    { "Created", "Kreiran" },
                    { "Held", "Održan" },
                    { "Cancelled", "Otkazan" },
                    { "DateAndTime", "Datum i vrijeme" },
                    { "RemovePhoto", "Ukloni fotografiju" },
                    { "ConfirmRemovePhoto", "Jeste li sigurni da želite ukloniti ovu fotografiju?" },
                    { "NoArchivedEvents", "Nema arhiviranih događaja" },
                    { "Report", "Izvještaj" },
                    { "CreatedEvents", "Kreirani događaji" },
                    { "HeldEvents", "Održani događaji" },
                    { "UpcomingEvents", "Nadolazeći događaji" },
                    { "Upcoming", "Nadolazeći" },
                    { "EventsByStatus", "Događaji po statusu" },
                    { "PdfGenerated", "PDF uspješno generiran!" },
                    { "PdfSavedTo", "Spremljeno u" },
                    { "OpenFile", "Otvori datoteku" },
                    { "PdfError", "Greška prilikom generiranja PDF-a" },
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
                    { "Slogan", "Plan your events in one place" },
                    { "MyEvents", "My Events" },
                    { "NoEvents", "No events created" },
                    { "Search", "Search..." },
                    { "NewEvent", "+ New Event" },
                    { "CreateNewEvent", "Create new event" },
                    { "EventName", "Event name" },
                    { "EnterEventName", "Enter name" },
                    { "Date", "Date" },
                    { "Time", "Time" },
                    { "Location", "Location" },
                    { "EnterLocation", "Enter location" },
                    { "Category", "Category" },
                    { "SelectCategory", "Select" },
                    { "CreateEvent", "Create event" },
                    { "Cancel", "Cancel" },
                    { "Save", "Save" },
                    { "Delete", "Delete" },
                    { "Edit", "Edit" },
                    { "CategoryBirthday", "Birthday" },
                    { "CategoryParty", "Party" },
                    { "CategoryMeeting", "Meeting" },
                    { "CategoryTrip", "Trip" },
                    { "CategorySport", "Sport" },
                    { "CategoryOther", "Other" },
                    { "EventDetails", "Event Details" },
                    { "Back", "← Back" },
                    { "SaveChanges", "Save changes" },
                    { "DeleteEvent", "🗑️ Delete event" },
                    { "ConfirmDelete", "Are you sure you want to delete this event?" },
                    { "Confirm", "Confirm" },
                    { "EventUpdated", "Event successfully updated!" },
                    { "EventDeleted", "Event successfully deleted!" },
                    { "Error", "Error" },
                    { "EnterName", "Please enter a name." },
                    { "SaveError", "Error while saving." },
                    { "ArchivedEvents", "Archived Events" },
                    { "AddReflectionAndPhoto", "Add reflection and photo" },
                    { "AddReflection", "Add reflection..." },
                    { "AddPhoto", "Add photo" },
                    { "Photos", "Photos" },
                    { "Reflection", "Reflection" },
                    { "SaveReflection", "Save reflection" },
                    { "ReflectionSaved", "Reflection saved successfully!" },
                    { "SelectPhoto", "Select photo" },
                    { "PhotoAdded", "Photo added successfully!" },
                    { "Overview", "Overview" },
                    { "ToDo", "To - Do" },
                    { "Tasks", "Add tasks" },
                    { "GeneratePDF", "Generate PDF" },
                    { "SendEmail", "Send E-mail" },
                    { "EventInfo", "Event Information" },
                    { "Status", "Status" },
                    { "Created", "Created" },
                    { "Held", "Held" },
                    { "Cancelled", "Cancelled" },
                    { "DateAndTime", "Date and time" },
                    { "RemovePhoto", "Remove photo" },
                    { "ConfirmRemovePhoto", "Are you sure you want to remove this photo?" },
                    { "NoArchivedEvents", "No archived events" },
                    { "Report", "Report" },
                    { "CreatedEvents", "Created events" },
                    { "HeldEvents", "Held events" },
                    { "UpcomingEvents", "Upcoming events" },
                    { "Upcoming", "Upcoming" },
                    { "EventsByStatus", "Events by status" },
                    { "PdfGenerated", "PDF generated successfully!" },
                    { "PdfSavedTo", "Saved to" },
                    { "OpenFile", "Open file" },
                    { "PdfError", "Error generating PDF" },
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

        public static List<string> GetCategories()
        {
            return new List<string>
            {
                GetString("CategoryBirthday"),
                GetString("CategoryParty"),
                GetString("CategoryMeeting"),
                GetString("CategoryTrip"),
                GetString("CategorySport"),
                GetString("CategoryOther")
            };
        }
    }
}
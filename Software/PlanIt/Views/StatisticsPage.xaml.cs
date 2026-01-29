using System;
using System.Windows;
using System.Windows.Controls;
using BusinessLogicLayer;
using PlanIt.Resources;

namespace PlanIt.Views
{
    public partial class StatisticsPage : Page // Marija Bilić
    {
        private DogadajServices _dogadajServices = new DogadajServices();

        public StatisticsPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadStatistics();
            UpdateLanguage();
        }

        private void LoadStatistics()
        {
            int userId = MainWindow.CurrentUser.Organizator_id;

            var allEvents = _dogadajServices.GetDogadajiByOrganizer(userId);
            var futureEvents = _dogadajServices.GetFutureDogadjajiByOrganizer(userId);
            var pastEvents = _dogadajServices.GetPastDogadjajiByOrganizer(userId);

            int totalCreated = allEvents?.Count ?? 0;
            int heldCount = pastEvents?.Count ?? 0;
            int upcomingCount = futureEvents?.Count ?? 0;

            txtCreatedCount.Text = totalCreated.ToString();
            txtHeldCount.Text = heldCount.ToString();
            txtUpcomingCount.Text = upcomingCount.ToString();

            UpdateChart(totalCreated, heldCount, upcomingCount);
        }

        private void UpdateChart(int created, int held, int upcoming)
        {
            double maxValue = Math.Max(Math.Max(created, held), Math.Max(upcoming, 1));
            double maxHeight = 200;

            barCreated.Height = (created / maxValue) * maxHeight;
            barHeld.Height = (held / maxValue) * maxHeight;
            barUpcoming.Height = (upcoming / maxValue) * maxHeight;

            if (barCreated.Height < 10) barCreated.Height = 10;
            if (barHeld.Height < 10) barHeld.Height = 10;
            if (barUpcoming.Height < 10) barUpcoming.Height = 10;
        }

        private void UpdateLanguage()
        {
            txtTitle.Text = LanguageManager.GetString("Report");
            lblCreated.Text = LanguageManager.GetString("CreatedEvents");
            lblHeld.Text = LanguageManager.GetString("HeldEvents");
            lblUpcoming.Text = LanguageManager.GetString("UpcomingEvents");
            lblChartTitle.Text = LanguageManager.GetString("EventsByStatus");
            lblBarCreated.Text = LanguageManager.GetString("Created");
            lblBarHeld.Text = LanguageManager.GetString("Held");
            lblBarUpcoming.Text = LanguageManager.GetString("Upcoming");
        }
    }
}
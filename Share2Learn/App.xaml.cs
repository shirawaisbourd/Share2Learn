using Share2Learn.Models;
using Share2Learn.Views;

namespace Share2Learn
{
    public partial class App : Application
    {
        /// <summary>Holds the signed-in user for the lifetime of the session.</summary>
        public AppUser? CurrentUser { get; set; } = null;

        private readonly LandingPage _landingPage;

        public App(LandingPage landingPage)
        {
            InitializeComponent();
            _landingPage = landingPage;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(_landingPage));
        }
    }
}

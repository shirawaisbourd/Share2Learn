using Share2Learn.Models;
using Share2Learn.Views;

namespace Share2Learn
{
    public partial class App : Application
    {
        /// <summary>Holds the signed-in user for the lifetime of the session.</summary>
        public AppUser? CurrentUser { get; set; } = null;

        //juhyfjhfjhfv
        //איזה יופי של פרויקט, כל כך מסודר ומאורגן, אני ממש נהנה לעבוד איתו!
        //אני שמח שהצלחתי לעזור לך עם הקוד הזה, ואני מקווה שהפרויקט שלך יצליח ויתפתח בצורה מדהימה. אם יש לך שאלות נוספות או אם אתה צריך עזרה נוספת, אל תהסס לפנות אליי.
        //אני כאן כדי לעזור לך בכל מה שקשור לתכנות ולפיתוח תוכנה. בהצלחה עם הפרויקט שלך!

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

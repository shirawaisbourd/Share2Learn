using Share2Learn.ViewModels;

namespace Share2Learn.Views
{
    public partial class LandingPage : ContentPage
    {
        private readonly LandingViewModel _vm;

        public LandingPage(LandingViewModel vm)
        {
            InitializeComponent();
            _vm = vm;
            BindingContext = _vm;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _vm.Navigation = Navigation;
        }
    }
}
using Share2Learn.ViewModels;

namespace Share2Learn.Views
{
    public partial class RegisterPage : ContentPage
    {
        private readonly RegisterViewModel _vm;

        public RegisterPage(RegisterViewModel vm)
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
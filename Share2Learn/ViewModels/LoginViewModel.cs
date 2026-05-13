using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Share2Learn.Service.DBService;

namespace Share2Learn.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly IAppUserRepository _dbService;

        public INavigation Navigation { get; set; } = null!;

        [ObservableProperty] private bool _isBusy;
        [ObservableProperty] private string _errorMessage = string.Empty;
        [ObservableProperty] private string _userEmail = string.Empty;
        [ObservableProperty] private string _userPassword = string.Empty;

        public LoginViewModel(IAppUserRepository dbService)
        {
            _dbService = dbService;

            // Debug prefill — remove before release
            UserEmail = "";
            UserPassword = "";
        }

        // ── Sign In ──────────────────────────────────────────────────────────
        [RelayCommand]
        private async Task SignIn()
        {
            ErrorMessage = string.Empty;
            try
            {
                IsBusy = true;
                var user = await _dbService.SignInAsync(UserEmail.Trim(), UserPassword);

                IsBusy = false;

                // Store in App session
                (App.Current as App)!.CurrentUser = user;

                // Navigate to main shell
                var mainPage = IPlatformApplication.Current!.Services.GetRequiredService<Views.MainPage>();
                Application.Current!.Windows[0].Page = new NavigationPage(mainPage);
            }
            catch (Exception ex)
            {
                IsBusy = false;
                ErrorMessage = ex.Message;
            }
        }

        // ── Navigate to Sign Up ──────────────────────────────────────────────
        [RelayCommand]
        private async Task NavigateToSignUp()
        {
            try
            {
                var page = IPlatformApplication.Current!.Services
                               .GetRequiredService<Views.RegisterPage>();
                await Navigation.PushAsync(page);
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        //// ── Forgot Password ──────────────────────────────────────────────────
        //[RelayCommand]
        //private async Task ForgotPassword()
        //{
        //    // TODO: navigate to a ForgotPasswordPage or call Firebase reset email
        //    await Shell.Current.DisplayAlert(
        //        "Forgot Password",
        //        "A password reset link will be sent to your email.",
        //        "OK");
        //}
    }
}
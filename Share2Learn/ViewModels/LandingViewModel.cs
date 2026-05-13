using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Share2Learn.ViewModels
{
    public partial class LandingViewModel : ObservableObject
    {
        public INavigation Navigation { get; set; } = null!;

        [RelayCommand]
        private async Task NavigateToSignUp()
        {
            await Navigation.PushAsync(new Views.RegisterPage(
                IPlatformApplication.Current!.Services.GetRequiredService<RegisterViewModel>()
            ));
        }

        [RelayCommand]
        private async Task NavigateToSignIn()
        {
            await Navigation.PushAsync(new Views.LoginPage(
                IPlatformApplication.Current!.Services.GetRequiredService<LoginViewModel>()
            ));
        }
    }
}
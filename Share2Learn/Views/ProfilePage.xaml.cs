using Share2Learn.ViewModels;

namespace Share2Learn.Views;

public partial class ProfilePage : ContentPage
{
    private readonly ProfileViewModel _vm;

    public ProfilePage(ProfileViewModel viewModel)
    {
        InitializeComponent();
        _vm = viewModel;
        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadUser();
    }

    private async void OnHomeTapped(object sender, TappedEventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnCalendarTapped(object sender, TappedEventArgs e)
    {
        var user = (Application.Current as App)?.CurrentUser;
        if (user?.Role == "Mentor")
        {
            var mentorPage = IPlatformApplication.Current!.Services.GetRequiredService<MentorCalendarPage>();
            await Navigation.PushAsync(mentorPage);
        }
        else
        {
            var calendarPage = IPlatformApplication.Current!.Services.GetRequiredService<CalendarPage>();
            await Navigation.PushAsync(calendarPage);
        }
    }
}

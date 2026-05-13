using Share2Learn.ViewModels;

namespace Share2Learn.Views;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _vm;

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        _vm = viewModel;
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }

    private async void OnDeleteSessionTapped(object sender, TappedEventArgs e)
    {
        if (sender is BindableObject bo && bo.BindingContext is SessionDisplayItem item)
            await _vm.DeleteSession(item);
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

    private async void OnProfileTapped(object sender, TappedEventArgs e)
    {
        var profilePage = IPlatformApplication.Current!.Services.GetRequiredService<ProfilePage>();
        await Navigation.PushAsync(profilePage);
    }
}

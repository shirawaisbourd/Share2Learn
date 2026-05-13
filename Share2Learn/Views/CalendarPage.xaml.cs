using Share2Learn.ViewModels;

namespace Share2Learn.Views;

public partial class CalendarPage : ContentPage
{
    private readonly CalendarViewModel _vm;

    public CalendarPage(CalendarViewModel viewModel)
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

    private async void OnRequestTapped(object sender, EventArgs e)
    {
        if (sender is BindableObject bo && bo.BindingContext is AvailabilitySlotDisplayItem item)
        {
            try
            {
                await _vm.RequestSlot(item);
                var bookingPage = new BookingSentPage();
                await Navigation.PushAsync(bookingPage);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }
    }

    private async void OnHomeTapped(object sender, TappedEventArgs e)
    {
        await Navigation.PopToRootAsync();
    }

    private async void OnProfileTapped(object sender, TappedEventArgs e)
    {
        var profilePage = IPlatformApplication.Current!.Services.GetRequiredService<ProfilePage>();
        await Navigation.PushAsync(profilePage);
    }
}

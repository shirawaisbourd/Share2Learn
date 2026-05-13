using Share2Learn.ViewModels;

namespace Share2Learn.Views;

public partial class MentorCalendarPage : ContentPage
{
    private readonly MentorCalendarViewModel _vm;

    public MentorCalendarPage(MentorCalendarViewModel viewModel)
    {
        InitializeComponent();
        _vm = viewModel;
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _vm.Navigation = Navigation;
        await _vm.LoadAsync();
    }

    private void OnSlotDayTapped(object sender, TappedEventArgs e)
    {
        if (sender is BindableObject bo && bo.BindingContext is SlotDay slot)
            _vm.SelectSlotDay(slot);
    }

    private async void OnDeleteSlotTapped(object sender, TappedEventArgs e)
    {
        if (sender is BindableObject bo && bo.BindingContext is MentorSlotDisplayItem item)
            await _vm.DeleteSlot(item);
    }

    private async void OnDeleteSessionTapped(object sender, TappedEventArgs e)
    {
        if (sender is BindableObject bo && bo.BindingContext is MentorSessionDisplayItem item)
            await _vm.DeleteSession(item);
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

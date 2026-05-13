using Share2Learn.ViewModels;

namespace Share2Learn.Views;

public partial class PendingRequestsPage : ContentPage
{
    private readonly PendingRequestsViewModel _vm;

    public PendingRequestsPage(PendingRequestsViewModel viewModel)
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

    private async void OnBackTapped(object sender, TappedEventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnApproveTapped(object sender, EventArgs e)
    {
        if (sender is BindableObject bo && bo.BindingContext is PendingRequestItem item)
            await _vm.Approve(item);
    }

    private async void OnDeclineTapped(object sender, EventArgs e)
    {
        if (sender is BindableObject bo && bo.BindingContext is PendingRequestItem item)
            await _vm.Decline(item);
    }
}

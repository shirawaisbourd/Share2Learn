namespace Share2Learn.Views;

public partial class BookingSentPage : ContentPage
{
    public BookingSentPage()
    {
        InitializeComponent();
    }

    private async void OnBackTapped(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}

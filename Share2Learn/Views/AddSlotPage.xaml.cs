using Share2Learn.ViewModels;

namespace Share2Learn.Views;

public partial class AddSlotPage : ContentPage
{
    private readonly AddSlotViewModel _vm;

    public AddSlotPage(AddSlotViewModel viewModel)
    {
        InitializeComponent();
        _vm = viewModel;
        BindingContext = _vm;
    }

    public void SetDate(string date)
    {
        _vm.SelectedDate = date;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.Navigation = Navigation;
    }

    // Code-behind handlers for CheckBox state — more reliable than TwoWay binding on Windows
    private void OnSubjectCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox cb && cb.BindingContext is SubjectItem item)
            item.IsSelected = e.Value;
    }

    private void OnGradeCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox cb && cb.BindingContext is GradeItem item)
            item.IsSelected = e.Value;
    }
}

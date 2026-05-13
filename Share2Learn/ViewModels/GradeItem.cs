using CommunityToolkit.Mvvm.ComponentModel;

namespace Share2Learn.ViewModels
{
    public partial class GradeItem : ObservableObject
    {
        public string Name { get; init; } = "";
        [ObservableProperty] private bool _isSelected;
    }
}

using CommunityToolkit.Mvvm.Input;

namespace MyGrades.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private ViewModelBase? _currentPage;

    public ViewModelBase? CurrentPage
    {
        get => _currentPage;
        private set
        {
            if (SetProperty(ref _currentPage, value))
            {
                OnPropertyChanged(nameof(IsHomePage));
                OnPropertyChanged(nameof(IsContentPage));
            }
        }
    }

    public bool IsHomePage => CurrentPage is null;
    public bool IsContentPage => CurrentPage is not null;

    [RelayCommand]
    private void NavigateToAddMaterie() => CurrentPage = new AddMaterieViewModel(GoHome);



    private void GoHome() => CurrentPage = null;
}


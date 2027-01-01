using CommunityToolkit.Mvvm.Input;
using MyGrades.Entities;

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

    [RelayCommand]
    private void NavigateToAdaugaNote() => CurrentPage = new AdaugaNoteViewModel(
        GoHome,
        GoToCourseNote);

    private void GoToCourseNote(Materie materie) =>
        CurrentPage = new AdaugaNotaCursViewModel(materie, NavigateToAdaugaNote);



    private void GoHome() => CurrentPage = null;
}


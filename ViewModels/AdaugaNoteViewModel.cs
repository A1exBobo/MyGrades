using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyGrades.Entities;
using MyGrades.Repositories;

namespace MyGrades.ViewModels;

public partial class AdaugaNoteViewModel : ViewModelBase
{
    private readonly Action _goHome;
    private readonly Action<Materie> _goToCourseNote;

    public AdaugaNoteViewModel(
        Action goHome,
        Action<Materie> goToCourseNote)
    {
        _goHome = goHome;
        _goToCourseNote = goToCourseNote;
        Materii = new ObservableCollection<Materie>(new MaterieRepo().GetAll());
        StatusMessage = Materii.Count == 0 ? "Nu există materii înregistrate. Adaugă mai întâi o materie." : "";
    }

    [ObservableProperty]
    private ObservableCollection<Materie> materii = new();

    [ObservableProperty]
    private Materie? selectedMaterie;

    [ObservableProperty]
    private string statusMessage = "";

    [RelayCommand]
    private void AddCourseNote()
    {
        if (SelectedMaterie is null)
        {
            StatusMessage = "Selectează mai întâi materia.";
            return;
        }

        _goToCourseNote(SelectedMaterie);
    }


    [RelayCommand]
    private void Cancel() => _goHome();
}

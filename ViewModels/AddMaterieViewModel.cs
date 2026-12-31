
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using MyGrades.Entities;
using MyGrades.Repositories;

namespace MyGrades.ViewModels;

public partial class AddMaterieViewModel : ViewModelBase
{
    private readonly MaterieRepo _materieRepo = new();
    private readonly SemestruRepo _semestruRepo = new();
    private readonly Action _goHome;

    public AddMaterieViewModel(Action goHome)
    {
        _goHome = goHome;
        Semestre = new ObservableCollection<Semestru>(_semestruRepo.GetAll());
    }

    [ObservableProperty]
    private string nume = "";

    [ObservableProperty]
    private string numarCredite = "";

    [ObservableProperty]
    private string pondereCurs = "";

    [ObservableProperty]
    private ObservableCollection<Semestru> semestre = new();

    [ObservableProperty]
    private Semestru? selectedSemestru;

    [ObservableProperty]
    private string statusMessage = "";

    [RelayCommand]
    private void AddMaterie()
    {
        if (string.IsNullOrWhiteSpace(Nume))
        {
            StatusMessage = "Introdu numele materiei.";
            return;
        }

        if (!int.TryParse(NumarCredite, out int credite))
        {
            StatusMessage = "Introdu un număr valid de credite.";
            return;
        }

        if (credite <= 0)
        {
            StatusMessage = "Numărul de credite trebuie să fie mai mare decât zero.";
            return;
        }

        if (!int.TryParse(PondereCurs, out int pondere))
        {
            StatusMessage = "Introdu o pondere validă pentru curs.";
            return;
        }

        if (pondere is < 0 or > 100)
        {
            StatusMessage = "Ponderea cursului trebuie să fie între 0 și 100%.";
            return;
        }

        if (SelectedSemestru == null)
        {
            StatusMessage = "Selectează semestrul materiei.";
            return;
        }

        Materie materie = new()
        {
            Nume = Nume,
            NumarCredite = credite,
            PondereCurs = pondere,
            SemestruId = SelectedSemestru.Id
        };

        try
        {
            materie.Id = _materieRepo.Save(materie);
            StatusMessage = "Materia a fost adăugată.";
            Nume = "";
            NumarCredite = "";
            PondereCurs = "";
            SelectedSemestru = null;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Materia nu a putut fi salvată: {ex.Message}";
        }
    }

    [RelayCommand]
    private void Cancel() => _goHome();
}

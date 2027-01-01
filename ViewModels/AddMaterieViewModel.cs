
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
    private bool configureazaCurs;

    [ObservableProperty]
    private bool areDistribuita;

    [ObservableProperty]
    private bool configureazaLaborator;

    [ObservableProperty]
    private bool areProiect;

    [ObservableProperty]
    private string pondereProiect = "";

    [ObservableProperty]
    private bool areSeminar;

    [ObservableProperty]
    private string pondereSeminar = "";

    [ObservableProperty]
    private ObservableCollection<Semestru> semestre = new();

    [ObservableProperty]
    private Semestru? selectedSemestru;

    [ObservableProperty]
    private string statusMessage = "";


    [RelayCommand]
    private void ToggleConfigCurs() => ConfigureazaCurs = !ConfigureazaCurs;

    [RelayCommand]
    private void ToggleConfigLaborator() => ConfigureazaLaborator = !ConfigureazaLaborator;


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

        int pondereProiectValue = 0;
        if (ConfigureazaLaborator && AreProiect)
        {
            if (!int.TryParse(PondereProiect, out pondereProiectValue) || pondereProiectValue is < 1 or > 100)
            {
                StatusMessage = "Ponderea proiectului trebuie să fie un număr între 1 și 100%.";
                return;
            }
        }

        int pondereSeminarValue = 0;
        if (ConfigureazaLaborator && AreSeminar)
        {
            if (!int.TryParse(PondereSeminar, out pondereSeminarValue) || pondereSeminarValue is < 1 or > 100)
            {
                StatusMessage = "Ponderea seminarului trebuie să fie un număr între 1 și 100%.";
                return;
            }
        }

        if (pondereProiectValue + pondereSeminarValue > 100)
        {
            StatusMessage = "Ponderea proiectului și a seminarului nu poate depăși 100%.";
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
            var curs = new Curs { AreDistribuita = AreDistribuita };
            Laborator? laborator = ConfigureazaLaborator
                ? new Laborator
                {
                    PondereProiect = AreProiect ? pondereProiectValue : 0,
                    PondereSeminar = AreSeminar ? pondereSeminarValue : 0
                }
                : null;

            materie.Id = _materieRepo.SaveWithComponents(materie, curs, laborator);
            StatusMessage = "Materia, cursul și configurarea laboratorului au fost salvate.";
            Nume = "";
            NumarCredite = "";
            PondereCurs = "";
            ConfigureazaCurs = false;
            AreDistribuita = false;
            ConfigureazaLaborator = false;
            AreProiect = false;
            PondereProiect = "";
            AreSeminar = false;
            PondereSeminar = "";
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

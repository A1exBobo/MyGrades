
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using MyGrades.Entities;

namespace MyGrades.ViewModels;

public partial class AddMaterieViewModel : ObservableObject
{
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

    [RelayCommand]
    private void AddMaterie()
    {
        if (string.IsNullOrWhiteSpace(Nume))
            return;

        if (!int.TryParse(NumarCredite, out int credite))
            return;

        if (!int.TryParse(PondereCurs, out int pondere))
            return;

        if (SelectedSemestru == null)
            return;

        Materie materie = new()
        {
            Nume = Nume,
            NumarCredite = credite,
            PondereCurs = pondere,
            SemestruId = SelectedSemestru.Id
        };

        // Urmează integrarea cu backend-ul.
    }
}

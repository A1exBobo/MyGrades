using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyGrades.Entities;
using MyGrades.Repositories;

namespace MyGrades.ViewModels;

public partial class AdaugaNotaCursViewModel : ViewModelBase
{
    private readonly Action _goBack;
    private readonly CursRepo _cursRepo = new();
    private readonly DistribuitaRepo _distribuitaRepo = new();
    private readonly Curs? _curs;
    private Distribuita? _notaInAsteptare;
    private float _notaNouaInAsteptare;
    private int _numarEvaluareInAsteptare;

    public AdaugaNotaCursViewModel(Materie materie, Action goBack)
    {
        Materie = materie;
        _goBack = goBack;
        _curs = _cursRepo.GetByMaterie(materie.Id);
        AreDistribuita = _curs?.AreDistribuita == true;
        TitluNota = AreDistribuita ? "Adaugă notă la distribuită" : "Adaugă nota de examen";
        EtichetaNota = AreDistribuita ? "Nota distribuitei" : "Nota examenului";

        NumereDistribuite = new ObservableCollection<int>();
        if (AreDistribuita)
        {
            NumereDistribuite.Add(1);
            NumereDistribuite.Add(2);
            SelectedNumarDistribuita = 1;
        }
    }

    public Materie Materie { get; }
    public bool AreDistribuita { get; }
    public string TitluNota { get; }
    public string EtichetaNota { get; }
    public ObservableCollection<int> NumereDistribuite { get; }

    [ObservableProperty]
    private int selectedNumarDistribuita;

    [ObservableProperty]
    private string nota = "";

    [ObservableProperty]
    private string statusMessage = "";

    [ObservableProperty]
    private bool overwriteConfirmationVisible;

    [ObservableProperty]
    private string overwriteConfirmationMessage = "";

    [RelayCommand]
    private void SaveNote()
    {
        if (!TryParseGrade(Nota, out var valoareNota) || valoareNota is < 1 or > 10)
        {
            StatusMessage = "Nota trebuie să fie un număr între 1 și 10.";
            return;
        }

        if (_curs is null)
        {
            StatusMessage = "Nu a fost găsit cursul pentru materia selectată.";
            return;
        }

        try
        {
            var numarEvaluare = AreDistribuita ? SelectedNumarDistribuita : 1;
            var notaExistenta = _distribuitaRepo.GetByCursAndNumarEvaluare(_curs.ID, numarEvaluare);
            if (notaExistenta?.Nota is not null)
            {
                _notaInAsteptare = notaExistenta;
                _notaNouaInAsteptare = valoareNota;
                _numarEvaluareInAsteptare = numarEvaluare;
                var numeEvaluare = AreDistribuita ? $"distribuita {numarEvaluare}" : "nota de examen";
                OverwriteConfirmationMessage = $"{numeEvaluare} are deja nota {notaExistenta.Nota:0.##}. Vrei să o suprascrii cu {valoareNota:0.##}?";
                OverwriteConfirmationVisible = true;
                return;
            }

            SalveazaNota(notaExistenta, numarEvaluare, valoareNota);
        }
        catch (Exception ex)
        {
            StatusMessage = $"Nota nu a putut fi salvată: {ex.Message}";
        }
    }

    [RelayCommand]
    private void ConfirmOverwrite()
    {
        if (_notaInAsteptare is null)
            return;

        try
        {
            SalveazaNota(_notaInAsteptare, _numarEvaluareInAsteptare, _notaNouaInAsteptare);
        }
        catch (Exception ex)
        {
            StatusMessage = $"Nota nu a putut fi suprascrisă: {ex.Message}";
        }
        finally
        {
            InchideConfirmareaSuprascrierii();
        }
    }

    [RelayCommand]
    private void CancelOverwrite() => InchideConfirmareaSuprascrierii();

    private void SalveazaNota(Distribuita? notaExistenta, int numarEvaluare, float valoareNota)
    {
        if (notaExistenta is null)
        {
            _distribuitaRepo.Save(new Distribuita
            {
                CursId = _curs!.ID,
                NumarEvaluare = numarEvaluare,
                Nota = valoareNota
            });
        }
        else
        {
            notaExistenta.Nota = valoareNota;
            _distribuitaRepo.Update(notaExistenta);
        }

        StatusMessage = AreDistribuita
            ? $"Nota pentru distribuita {numarEvaluare} a fost salvată."
            : "Nota de examen a fost salvată.";
        Nota = "";
    }

    private void InchideConfirmareaSuprascrierii()
    {
        OverwriteConfirmationVisible = false;
        _notaInAsteptare = null;
    }

    [RelayCommand]
    private void GoBack() => _goBack();

    private static bool TryParseGrade(string value, out float grade) =>
        float.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out grade)
        || float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out grade);
}

using Projekat.Data;
using Projekat.Models;
using Projekat.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;

namespace Projekat.ViewModels
{
    public class StudentViewModel : BaseViewModel, INotifyPropertyChanged, IDataErrorInfo
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private readonly StudentService _studentService;
        private List<Student> _allStudents;

        public ObservableCollection<Student> Students { get; set; } = new ObservableCollection<Student>();

        public ObservableCollection<int> Godine { get; } = new ObservableCollection<int> { 1, 2, 3, 4, 5 };

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged(nameof(SearchText));
                    ApplyFilter();
                }
            }
        }

        private Student _selectedStudent;
        public Student SelectedStudent
        {
            get => _selectedStudent;
            set
            {
                if (_selectedStudent != value)
                {
                    _selectedStudent = value;
                    if (value != null)
                    {
                        Ime = value.Ime;
                        Prezime = value.Prezime;
                        BrojIndeksa = value.BrojIndeksa;
                        Smer = value.Smer;
                        GodinaUpisa = value.GodinaUpisa;
                        GodinaStudija = value.GodinaStudija;
                    }
                    OnPropertyChanged(nameof(SelectedStudent));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        private string _ime;
        public string Ime
        {
            get => _ime;
            set { _ime = value; OnPropertyChanged(nameof(Ime)); CommandManager.InvalidateRequerySuggested(); }
        }

        private string _prezime;
        public string Prezime
        {
            get => _prezime;
            set { _prezime = value; OnPropertyChanged(nameof(Prezime)); CommandManager.InvalidateRequerySuggested(); }
        }

        private int _brojIndeksa;
        public int BrojIndeksa
        {
            get => _brojIndeksa;
            set { _brojIndeksa = value; OnPropertyChanged(nameof(BrojIndeksa)); CommandManager.InvalidateRequerySuggested(); }
        }

        private string _smer;
        public string Smer
        {
            get => _smer;
            set { _smer = value; OnPropertyChanged(nameof(Smer)); CommandManager.InvalidateRequerySuggested(); }
        }

        private int _godinaUpisa;
        public int GodinaUpisa
        {
            get => _godinaUpisa;
            set { _godinaUpisa = value; OnPropertyChanged(nameof(GodinaUpisa)); CommandManager.InvalidateRequerySuggested(); }
        }

        private int _godinaStudija = 1;
        public int GodinaStudija
        {
            get => _godinaStudija;
            set { _godinaStudija = value; OnPropertyChanged(nameof(GodinaStudija)); CommandManager.InvalidateRequerySuggested(); }
        }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ClearCommand { get; }

        public string Error => null;
        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case nameof(Ime):
                        if (string.IsNullOrWhiteSpace(Ime)) return "Ime je obavezno.";
                        if (Ime.Length > 50) return "Ime ne sme biti duže od 50 karaktera.";
                        break;
                    case nameof(Prezime):
                        if (string.IsNullOrWhiteSpace(Prezime)) return "Prezime je obavezno.";
                        if (Prezime.Length > 50) return "Prezime ne sme biti duže od 50 karaktera.";
                        break;
                    case nameof(BrojIndeksa):
                        if (BrojIndeksa <= 0) return "Broj indeksa mora biti pozitivan broj.";
                        break;
                    case nameof(Smer):
                        if (string.IsNullOrWhiteSpace(Smer)) return "Smer je obavezan.";
                        if (Smer.Length > 10) return "Smer ne sme biti duži od 10 karaktera.";
                        break;
                    case nameof(GodinaUpisa):
                        if (GodinaUpisa < 2000) return "Godina upisa mora biti veća od 2000.";
                        break;
                    case nameof(GodinaStudija):
                        if (GodinaStudija < 1 || GodinaStudija > 5) return "Godina studija mora biti između 1 i 5.";
                        break;
                }
                return null;
            }
        }

        public StudentViewModel(StudentService studentService)
        {
            _studentService = studentService;
            _allStudents = new List<Student>();

            UcitajStudenteAsync();

            AddCommand = new RelayCommand(o => DodajStudentaAsync(), o => CanSave());
            EditCommand = new RelayCommand(o => AzurirajStudentaAsync(), o => SelectedStudent != null && CanSave());
            DeleteCommand = new RelayCommand(o => ObrisiStudentaAsync(), o => SelectedStudent != null);
            ClearCommand = new RelayCommand(o => ClearForm(), o => HasFormData());
        }

        private async void UcitajStudenteAsync()
        {
            try
            {
                var studenti = await _studentService.UcitajSveStudenteAsync();
                _allStudents = studenti;
                ApplyFilter();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Greška pri učitavanju: {ex.Message}", "Greška", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void ApplyFilter()
        {
            if (string.IsNullOrWhiteSpace(_searchText))
            {
                Students.Clear();
                foreach (var student in _allStudents)
                    Students.Add(student);
            }
            else
            {
                var searchLower = _searchText.ToLower();
                var filtered = _allStudents.Where(s =>
                    s.Ime.ToLower().Contains(searchLower) ||
                    s.Prezime.ToLower().Contains(searchLower) ||
                    s.BrojIndeksa.ToString().Contains(searchLower) ||
                    s.Smer.ToLower().Contains(searchLower) ||
                    s.GodinaUpisa.ToString().Contains(searchLower)
                ).ToList();

                Students.Clear();
                foreach (var student in filtered)
                    Students.Add(student);
            }
        }

        private async void DodajStudentaAsync()
        {
            ValidateAllProperties();

            if (!CanSave())
            {
                System.Windows.MessageBox.Show("Popunite sva polja ispravno.", "Validacija", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            try
            {
                var noviStudent = new Student
                {
                    Ime = Ime,
                    Prezime = Prezime,
                    BrojIndeksa = BrojIndeksa,
                    Smer = Smer,
                    GodinaUpisa = GodinaUpisa,
                    GodinaStudija = GodinaStudija
                };

                var dodani = await _studentService.DodajStudentaAsync(noviStudent);
                _allStudents.Add(dodani);
                ApplyFilter();
                System.Windows.MessageBox.Show($"Student {dodani.Ime} {dodani.Prezime} je uspešno dodat.", "Uspeh", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                ResetForm();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Greška pri dodavanju: {ex.Message}", "Greška", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private async void AzurirajStudentaAsync()
        {
            if (SelectedStudent == null) return;

            ValidateAllProperties();
            if (!CanSave())
            {
                System.Windows.MessageBox.Show("Popunite sva polja ispravno.", "Validacija",
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                return;
            }

            try
            {
                var noviPodaci = new Student
                {
                    Ime = Ime,
                    Prezime = Prezime,
                    BrojIndeksa = BrojIndeksa,
                    Smer = Smer,
                    GodinaUpisa = GodinaUpisa,
                    GodinaStudija = GodinaStudija
                };

                await _studentService.AzurirajStudentaAsync(SelectedStudent.StudentID, noviPodaci);

                SelectedStudent.Ime = Ime;
                SelectedStudent.Prezime = Prezime;
                SelectedStudent.BrojIndeksa = BrojIndeksa;
                SelectedStudent.Smer = Smer;
                SelectedStudent.GodinaUpisa = GodinaUpisa;
                SelectedStudent.GodinaStudija = GodinaStudija;

                ApplyFilter();
                System.Windows.MessageBox.Show("Student uspešno ažuriran.", "Uspeh", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                ResetForm();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Greška pri ažuriranju: {ex.Message}", "Greška", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private async void ObrisiStudentaAsync()
        {
            if (SelectedStudent == null) return;

            var rezultat = System.Windows.MessageBox.Show(
                $"Da li želite da obrišete studenta {SelectedStudent.Ime} {SelectedStudent.Prezime}?",
                "Potvrda brisanja", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question);

            if (rezultat != System.Windows.MessageBoxResult.Yes) return;

            try
            {
                await _studentService.ObrisiStudentaAsync(SelectedStudent.StudentID);
                _allStudents.Remove(SelectedStudent);
                ApplyFilter();
                System.Windows.MessageBox.Show("Student uspešno obrisan.", "Uspeh", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                ResetForm();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Greška pri brisanju: {ex.Message}", "Greška", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void ResetForm()
        {
            SelectedStudent = null;
            Ime = string.Empty;
            Prezime = string.Empty;
            BrojIndeksa = 0;
            Smer = string.Empty;
            GodinaUpisa = DateTime.Now.Year;
            GodinaStudija = 1;
            SearchText = string.Empty;

            ValidateAllProperties();
        }

        private bool CanSave()
        {
            return this[nameof(Ime)] == null &&
                   this[nameof(Prezime)] == null &&
                   this[nameof(BrojIndeksa)] == null &&
                   this[nameof(Smer)] == null &&
                   this[nameof(GodinaUpisa)] == null &&
                   this[nameof(GodinaStudija)] == null;
        }

        private bool HasFormData()
        {
            return !string.IsNullOrWhiteSpace(Ime) ||
                   !string.IsNullOrWhiteSpace(Prezime) ||
                   BrojIndeksa > 0 ||
                   !string.IsNullOrWhiteSpace(Smer) ||
                   GodinaUpisa != DateTime.Now.Year ||
                   GodinaStudija != 1 ||
                   SelectedStudent != null;
        }

        private void ClearForm()
        {
            SelectedStudent = null;
            Ime = string.Empty;
            Prezime = string.Empty;
            BrojIndeksa = 0;
            Smer = string.Empty;
            GodinaUpisa = DateTime.Now.Year;
            GodinaStudija = 1;

            ValidateAllProperties();
            CommandManager.InvalidateRequerySuggested();
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void ValidateAllProperties()
        {
            OnPropertyChanged(nameof(Ime));
            OnPropertyChanged(nameof(Prezime));
            OnPropertyChanged(nameof(BrojIndeksa));
            OnPropertyChanged(nameof(Smer));
            OnPropertyChanged(nameof(GodinaUpisa));
            OnPropertyChanged(nameof(GodinaStudija));
        }
    }
}
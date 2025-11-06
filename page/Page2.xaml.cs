using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp4.page
{
    /// <summary>
    /// Логика взаимодействия для Page2.xaml
    /// </summary>
    public partial class Page2 : Page
    {
        public Doctor CurrentDoctor { get; set; }
        public ObservableCollection<Doctor> Doctors { get; set; } = new ObservableCollection<Doctor>();
        public ObservableCollection<patient> Patients { get; set; } = new ObservableCollection<patient>();
        public patient SelectedPatient { get; set; }
        public int PatientsCount => patient.GetAllPatients().Count;
        public WpfApp4.SystemInfo SystemInfo => WpfApp4.SystemInfo.Instance;

        public Page2(Doctor doctor, ObservableCollection<Doctor> doctors)
        {
            CurrentDoctor = doctor;
            Doctors = doctors;
            InitializeComponent();
            DataContext = this;

            LoadPatientsFromFiles();

            WpfApp4.SystemInfo.Instance.UpdateCounts();

        }

        private void LoadPatientsFromFiles()
        {
            try
            {
                Patients.Clear();
                patient.AllPatients.Clear();

                var loadedPatients = JSON.LoadPatientsFromFiles();

                foreach (var patientObj in loadedPatients)
                {
                    Patients.Add(patientObj);
                    patient.AllPatients.Add(patientObj);
                }

                if (Patients.Count == 0)
                {
                    LoadSamplePatients();
                }

                OnPropertyChanged(nameof(Patients));
                OnPropertyChanged(nameof(PatientsCount));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке пациентов: {ex.Message}");
            }
        }

        private void LoadSamplePatients()
        {
            var patient1 = new patient
            {
                Name = "Иван",
                LastName = "Иванов",
                MiddleName = "Иванович",
                Birthday = "01.01.1990",
                PhoneNumber = "+79001112233"
            };
            patient1.AppointmentStories.Add(new AppointmentStory
            {
                date = "02.10.2025",
                doctor_id = 2,
                Diagnosis = "ОРВИ",
                Recomendations = "Обильное питье, постельный режим, жаропонижающие при высокой температуре"
            });

            var patient2 = new patient
            {
                Name = "Мария",
                LastName = "Петрова",
                MiddleName = "Сергеевна",
                Birthday = "15.05.1985",
                PhoneNumber = "+79002223344"
            };

            Patients.Add(patient1);
            Patients.Add(patient2);
        }

        public void UpdatePatientsCount()
        {
            OnPropertyChanged(nameof(PatientsCount));
        }

        private void CreatePatient_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Page3(Patients));
        }

        private void StartAppointment_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Выберите пациента для начала приема");
                return;
            }
            NavigationService.Navigate(new Page4(SelectedPatient, Patients, CurrentDoctor, Doctors));
        }

        private void EditDoctorInfo_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Page1(Doctors, CurrentDoctor));
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new login());
        }

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }
}

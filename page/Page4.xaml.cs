using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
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
    /// Логика взаимодействия для Page4.xaml
    /// </summary>
    public partial class Page4 : Page
    {
        public patient CurrentPatient { get; set; }
        public ObservableCollection<patient> Patients { get; set; }
        public Doctor CurrentDoctor { get; set; }
        public ObservableCollection<Doctor> Doctors { get; set; }
        public AppointmentStory NewAppointment { get; set; } = new AppointmentStory();

        public Page4(patient patient, ObservableCollection<patient> patients, Doctor doctor, ObservableCollection<Doctor> doctors)
        {
            CurrentPatient = patient;
            Patients = patients;
            CurrentDoctor = doctor;
            Doctors = doctors;
            CurrentPatient.UpdateDoctorsFullNames(Doctors);
            InitializeComponent();
            DataContext = this;
        }

        private void SaveAppointment_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(NewAppointment[nameof(NewAppointment.Diagnosis)]))
            {
                MessageBox.Show("Введите диагноз");
                return;
            }

            NewAppointment.date = System.DateTime.Now.ToString("dd.MM.yyyy");
            NewAppointment.doctor_id = CurrentDoctor.Id;

            NewAppointment.DoctorFullName = CurrentDoctor.FullName;

            CurrentPatient.AppointmentStories.Add(NewAppointment);

            JSON.SavePatientToFile(CurrentPatient);

            NewAppointment = new AppointmentStory();

            DataContext = null;
            DataContext = this;

            MessageBox.Show("Прием сохранен!");
        }

        private void EditPatientInfo_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Page3(Patients, CurrentPatient));
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
    public class DoctorIdToNameConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int doctorId)
            {
                var mainWindow = App.Current.MainWindow;
                if (mainWindow?.Content is System.Windows.Controls.Frame frame)
                {
                    if (frame.Content is Page4 page4)
                    {
                        var doctor = page4.Doctors.FirstOrDefault(d => d.Id == doctorId);
                        return doctor != null ? doctor.FullName : $"Доктор ID: {doctorId}";
                    }
                }
            }
            return "Доктор не найден";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
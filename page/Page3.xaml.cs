using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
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
    /// Логика взаимодействия для Page3.xaml
    /// </summary>
    public partial class Page3 : Page
    {
        public ObservableCollection<patient> Patients { get; set; }
        public patient NewPatient { get; set; } = new patient();
        private patient _patientToEdit;

        public Page3(ObservableCollection<patient> patients, patient patientToEdit = null)
        {
            Patients = patients;
            if (patientToEdit != null)
            {
                _patientToEdit = patientToEdit;
                NewPatient = new patient
                {
                    Id = patientToEdit.Id,

                    Name = patientToEdit.Name,
                    LastName = patientToEdit.LastName,
                    MiddleName = patientToEdit.MiddleName,
                    Birthday = patientToEdit.Birthday,
                    PhoneNumber = patientToEdit.PhoneNumber
                };
            }
            InitializeComponent();
            DataContext = this;
        }

        public Page3(ObservableCollection<patient> patients) : this(patients, null) { }

        private void SavePatient_Click(object sender, RoutedEventArgs e)
        {
            if (!NewPatient.IsValid())
            {
                MessageBox.Show("Заполните все обязательные поля корректно (Имя, Фамилия, Дата рождения, Телефон)");
                return;
            }

            if (_patientToEdit != null)
            {
                _patientToEdit.Name = NewPatient.Name;
                _patientToEdit.LastName = NewPatient.LastName;
                _patientToEdit.MiddleName = NewPatient.MiddleName;
                _patientToEdit.Birthday = NewPatient.Birthday;
                _patientToEdit.PhoneNumber = NewPatient.PhoneNumber;
                _patientToEdit.Id = NewPatient.Id;

                JSON.SavePatientToFile(_patientToEdit);

                MessageBox.Show("Информация о пациенте обновлена!");
            }
            else
            {
                Patients.Add(NewPatient);
                patient.AllPatients.Add(NewPatient);

                JSON.SavePatientToFile(NewPatient);
                MessageBox.Show("Пациент успешно создан!");
            }

            NavigationService.GoBack();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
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
using WpfApp4.page;

namespace WpfApp4.page
{
    /// <summary>
    /// Логика взаимодействия для login.xaml
    /// </summary>
    public partial class login : Page
    {
        public ObservableCollection<Doctor> Doctors { get; set; } = new ObservableCollection<Doctor>();

        public login()
        {
            InitializeComponent();

            Doctors = JSON.LoadDoctorsFromFiles();

            //Doctors.Add(new Doctor { Id = 1, LastName = "Иванов", FirstName = "Иван", Patronymic = "Иванович", Specialization = "Терапевт", Password = "123456" });
            //Doctors.Add(new Doctor { Id = 2, LastName = "Петрова", FirstName = "Мария", Patronymic = "Сергеевна", Specialization = "Хирург", Password = "123456" });
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtDoctorId.Text) || !int.TryParse(txtDoctorId.Text, out int doctorId))
            {
                MessageBox.Show("Введите корректный ID");
                return;
            }

            var password = txtPassword.Password;
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите пароль");
                return;
            }

            var foundDoctor = FindDoctorByIdAndPassword(doctorId, password);
            if (foundDoctor != null)
            {
                NavigationService.Navigate(new Page2(foundDoctor, Doctors));
            }
            else
            {
                MessageBox.Show("Неверный ID или пароль");
            }
        }

        private Doctor FindDoctorByIdAndPassword(int id, string password)
        {
            foreach (var doctor in Doctors)
            {
                if (doctor.Id == id && doctor.Password == password)
                    return doctor;
            }
            return null;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Page1(Doctors));
        }
    }
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace WpfApp4.page
{
    public class AppointmentStory : INotifyPropertyChanged, IDataErrorInfo
    {
        private string _date;
        private int _doctor_id;
        private string _diagnosis;
        private string _recomendations;

        public string date
        {
            get => _date;
            set { _date = value; OnPropertyChanged(nameof(date)); }
        }

        public int doctor_id
        {
            get => _doctor_id;
            set { _doctor_id = value; OnPropertyChanged(nameof(doctor_id)); }
        }

        public string Diagnosis
        {
            get => _diagnosis;
            set { _diagnosis = value; OnPropertyChanged(nameof(Diagnosis)); }
        }

        public string Recomendations
        {
            get => _recomendations;
            set { _recomendations = value; OnPropertyChanged(nameof(Recomendations)); }
        }
        public string DoctorFullName { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string Error => null;
        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(Diagnosis) && string.IsNullOrWhiteSpace(Diagnosis))
                {
                    return "Диагноз не может быть пустым";
                }
                return string.Empty;
            }
        }
    }

    public class patient : INotifyPropertyChanged, IDataErrorInfo
    {
        private string _name;
        private int _id;
        private string _lastName;
        private string _middleName;
        private string _birthday;
        private string _phoneNumber;
        private ObservableCollection<AppointmentStory> _appointmentStories;

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        [JsonIgnore]
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(nameof(Id)); }
        }

        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(nameof(LastName)); }
        }

        public string MiddleName
        {
            get => _middleName;
            set { _middleName = value; OnPropertyChanged(nameof(MiddleName)); }
        }

        public string Birthday
        {
            get => _birthday;
            set
            {
                _birthday = value;
                OnPropertyChanged(nameof(Birthday));
                OnPropertyChanged(nameof(Age));
                OnPropertyChanged(nameof(LegalStatus));
            }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                _phoneNumber = value;
                OnPropertyChanged(nameof(PhoneNumber));
                OnPropertyChanged(nameof(FormattedPhoneNumber));
            }
        }

        public ObservableCollection<AppointmentStory> AppointmentStories
        {
            get => _appointmentStories;
            set
            {
                if (_appointmentStories != null)
                {
                    _appointmentStories.CollectionChanged -= AppointmentStories_CollectionChanged;
                }
                _appointmentStories = value;
                if (_appointmentStories != null)
                {
                    _appointmentStories.CollectionChanged += AppointmentStories_CollectionChanged;
                }

                OnPropertyChanged(nameof(AppointmentStories));
                OnPropertyChanged(nameof(DaysSinceLastAppointment));
            }
        }

        private void AppointmentStories_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged(nameof(DaysSinceLastAppointment));
        }

        public string FullName => $"{LastName} {Name} {MiddleName}";

        public static ObservableCollection<patient> AllPatients { get; set; } = new ObservableCollection<patient>();

        public static ObservableCollection<patient> GetAllPatients()
        {
            return AllPatients;
        }

        public patient()
        {
            AppointmentStories = new ObservableCollection<AppointmentStory>();
        }

        public Func<int, string> GetDoctorFullNameFunc { get; set; }

        public void UpdateDoctorsFullNames(ObservableCollection<Doctor> doctors)
        {
            if (AppointmentStories != null)
            {
                foreach (var appointment in AppointmentStories)
                {
                    var doctor = doctors?.FirstOrDefault(d => d.Id == appointment.doctor_id);
                    appointment.DoctorFullName = doctor != null ? doctor.FullName : $"Доктор ID: {appointment.doctor_id}";
                }
            }
        }

        public void AddToAllPatients()
        {
            if (!AllPatients.Contains(this))
            {
                AllPatients.Add(this);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public int Age
        {
            get
            {
                if (DateTime.TryParseExact(Birthday, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dob))
                {
                    var today = DateTime.Today;
                    var age = today.Year - dob.Year;
                    if (dob.Date > today.AddYears(-age)) age--;
                    return age;
                }
                return 0;
            }
        }

        public string LegalStatus => Age >= 18 ? "совершеннолетний" : "несовершеннолетний";

        public string FormattedPhoneNumber
        {
            get
            {
                if (string.IsNullOrEmpty(PhoneNumber)) return string.Empty;

                string digits = new string(PhoneNumber.Where(char.IsDigit).ToArray());

                if (digits.Length == 11 && (digits.StartsWith("8") || digits.StartsWith("7")))
                {
                    return $"+7 ({digits.Substring(1, 3)}) {digits.Substring(4, 3)} {digits.Substring(7, 2)} {digits.Substring(9, 2)}";
                }
                if (digits.Length == 10)
                {
                    return $"8 ({digits.Substring(0, 3)}) {digits.Substring(3, 3)} {digits.Substring(6, 2)} {digits.Substring(8, 2)}";
                }

                return PhoneNumber;
            }
        }

        private bool TryParseDate(string date, out DateTime parsedDate)
        {
            return DateTime.TryParseExact(date, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate) ||
                   DateTime.TryParse(date, CultureInfo.CurrentCulture, out parsedDate);
        }

        public string DaysSinceLastAppointment
        {
            get
            {
                if (AppointmentStories == null || AppointmentStories.Count == 0)
                {
                    return "Первый прием в клинике";
                }

                var lastAppointment = AppointmentStories
                    .Select(a => TryParseDate(a.date, out DateTime parsedDate) ? (DateTime?)parsedDate : null)
                    .Where(d => d.HasValue)
                    .OrderByDescending(d => d.Value)
                    .FirstOrDefault();

                if (lastAppointment == null)
                {
                    return "Первый прием в клинике";
                }

                DateTime lastDate = lastAppointment.Value;
                int days = (int)(DateTime.Today - lastDate.Date).TotalDays;

                if (days < 0) return "Прием в будущем";
                if (days == 0) return "Прием был сегодня";

                string dayWord;
                int lastDigit = days % 10;
                int lastTwoDigits = days % 100;

                if (lastTwoDigits >= 11 && lastTwoDigits <= 19)
                {
                    dayWord = "дней";
                }
                else if (lastDigit == 1)
                {
                    dayWord = "день";
                }
                else if (lastDigit >= 2 && lastDigit <= 4)
                {
                    dayWord = "дня";
                }
                else
                {
                    dayWord = "дней";
                }

                return $"{days} {dayWord} с предыдущего приема";
            }
        }

        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                string error = string.Empty;
                switch (columnName)
                {
                    case nameof(LastName):
                        if (string.IsNullOrWhiteSpace(LastName))
                            error = "Фамилия не может быть пустой";
                        break;
                    case nameof(Name):
                        if (string.IsNullOrWhiteSpace(Name))
                            error = "Имя не может быть пустым";
                        break;
                    case nameof(Birthday):
                        if (string.IsNullOrWhiteSpace(Birthday))
                        {
                            error = "Дата рождения не может быть пустой";
                        }
                        else if (!DateTime.TryParseExact(Birthday, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                        {
                            error = "Неверный формат даты (ожидается дд.мм.гггг)";
                        }
                        break;
                    case nameof(PhoneNumber):
                        if (string.IsNullOrWhiteSpace(PhoneNumber))
                        {
                            error = "Номер телефона не может быть пустым";
                        }
                        else
                        {
                            string digits = new string(PhoneNumber.Where(char.IsDigit).ToArray());

                            if (digits.Length == 11 && (digits.StartsWith("8") || digits.StartsWith("7")))
                            {
                            }
                            else if (digits.Length == 10)
                            {

                            }
                            else if (digits.Length < 10)
                            {
                                error = "Номер телефона должен содержать не менее 10 цифр";
                            }
                            else if (digits.Length > 11)
                            {
                                error = "Номер телефона содержит слишком много цифр";
                            }
                            else if (digits.Length == 11 && !digits.StartsWith("8") && !digits.StartsWith("7"))
                            {
                                error = "Номер телефона должен начинаться с 7 или 8";
                            }
                        }
                        break;
                }
                return error;
            }
        }

        public bool IsValid()
        {
            return string.IsNullOrEmpty(this[nameof(LastName)]) &&
                   string.IsNullOrEmpty(this[nameof(Name)]) &&
                   string.IsNullOrEmpty(this[nameof(Birthday)]) &&
                   string.IsNullOrEmpty(this[nameof(PhoneNumber)]);
        }
    }
}
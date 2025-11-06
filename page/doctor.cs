using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace WpfApp4.page
{
    public class Doctor : INotifyPropertyChanged, IDataErrorInfo
    {
        private int _id;
        private string _lastName;
        private string _firstName;
        private string _patronymic;
        private string _specialization;
        private string _password;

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

        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(nameof(FirstName)); }
        }

        public string Patronymic
        {
            get => _patronymic;
            set { _patronymic = value; OnPropertyChanged(nameof(Patronymic)); }
        }

        public string Specialization
        {
            get => _specialization;
            set { _specialization = value; OnPropertyChanged(nameof(Specialization)); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(nameof(Password)); }
        }

        public string FullName => $"{LastName} {FirstName} {Patronymic}";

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
                string error = string.Empty;
                switch (columnName)
                {
                    case nameof(LastName):
                        if (string.IsNullOrWhiteSpace(LastName))
                            error = "Фамилия не может быть пустой";
                        break;
                    case nameof(FirstName):
                        if (string.IsNullOrWhiteSpace(FirstName))
                            error = "Имя не может быть пустым";
                        break;
                    case nameof(Specialization):
                        if (string.IsNullOrWhiteSpace(Specialization))
                            error = "Специализация не может быть пустой";
                        break;
                    case nameof(Password):
                        if (string.IsNullOrWhiteSpace(Password) && Id == 0)
                            error = "Пароль не может быть пустым";
                        else if (!string.IsNullOrEmpty(Password) && Password.Length < 6)
                            error = "Пароль должен быть не менее 6 символов";
                        break;
                }
                return error;
            }
        }

        public bool IsValid()
        {
            return string.IsNullOrEmpty(this[nameof(LastName)]) &&
                   string.IsNullOrEmpty(this[nameof(FirstName)]) &&
                   string.IsNullOrEmpty(this[nameof(Specialization)]);
        }
    }
}
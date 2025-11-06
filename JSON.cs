using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;
using WpfApp4.page;

namespace WpfApp4
{
    public static class JSON
    {
        private static readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public static int GenerateDoctorId()
        {
            try
            {
                var files = Directory.GetFiles(Directory.GetCurrentDirectory(), "D_*.json");
                var maxId = files.Select(f =>
                {
                    var fileName = Path.GetFileNameWithoutExtension(f);
                    var idStr = fileName.Replace("D_", "");
                    return int.TryParse(idStr, out int id) ? id : 0;
                }).DefaultIfEmpty(0).Max();

                return maxId + 1;
            }
            catch (Exception)
            {
                return 1;
            }
        }

        public static int GeneratePatientId()
        {
            try
            {
                var files = Directory.GetFiles(Directory.GetCurrentDirectory(), "P_*.json");
                var maxId = files.Select(f =>
                {
                    var fileName = Path.GetFileNameWithoutExtension(f);
                    var idStr = fileName.Replace("P_", "");

                    if (idStr.Length == 7 && int.TryParse(idStr, out int id))
                    {
                        return id;
                    }
                    return 0;

                }).DefaultIfEmpty(1000000).Max();

                return maxId + 1;
            }
            catch (Exception)
            {
                return 1000000;
            }
        }

        // Сохранение доктора в JSON файл
        public static void SaveDoctorToFile(Doctor doctor)
        {
            try
            {
                var doctorData = new
                {
                    doctor.LastName,
                    doctor.FirstName,
                    doctor.Patronymic,
                    Specialisation = doctor.Specialization,
                    doctor.Password
                };

                string fileName = $"D_{doctor.Id}.json";
                string json = JsonSerializer.Serialize(doctorData, _options);
                File.WriteAllText(fileName, json);

                SystemInfo.Instance.UpdateCounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении файла доктора: {ex.Message}");
            }
        }

        // Сохранение пациента в JSON файл
        public static void SavePatientToFile(patient patient)
        {
            try
            {
                if (patient.Id == 0)
                {
                    patient.Id = GeneratePatientId();
                }

                string fileName = $"P_{patient.Id:D7}.json";

                var jsonString = JsonSerializer.Serialize(patient, _options);
                File.WriteAllText(fileName, jsonString);

                SystemInfo.Instance.UpdateCounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении пациента: {ex.Message}");
            }
        }

        private static string GetPatientId(patient patient)
        {
            string input = $"{patient.LastName}{patient.Name}{patient.MiddleName}{patient.Birthday}";
            return Math.Abs(input.GetHashCode()).ToString().PadLeft(7, '0').Substring(0, 7);
        }

        public static ObservableCollection<Doctor> LoadDoctorsFromFiles()
        {
            var doctors = new ObservableCollection<Doctor>();

            try
            {
                var doctorFiles = Directory.GetFiles(Directory.GetCurrentDirectory(), "D_*.json");

                foreach (var file in doctorFiles)
                {
                    try
                    {
                        string json = File.ReadAllText(file);

                        var doctorData = JsonSerializer.Deserialize<DoctorFileData>(json, _options);

                        if (doctorData != null)
                        {
                            string fileName = Path.GetFileNameWithoutExtension(file);
                            int id = int.Parse(fileName.Substring(2));

                            var doctor = new Doctor
                            {
                                Id = id,
                                LastName = doctorData.LastName,
                                FirstName = doctorData.FirstName,
                                Patronymic = doctorData.Patronymic,
                                Specialization = doctorData.Specialisation,
                                Password = doctorData.Password
                            };

                            doctors.Add(doctor);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при загрузке файла {file}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке докторов: {ex.Message}");
            }

            return doctors;
        }

        public static ObservableCollection<patient> LoadPatientsFromFiles()
        {
            var patients = new ObservableCollection<patient>();

            try
            {
                var patientFiles = Directory.GetFiles(Directory.GetCurrentDirectory(), "P_*.json");

                foreach (var file in patientFiles)
                {
                    try
                    {
                        string json = File.ReadAllText(file);
                        var patientData = JsonSerializer.Deserialize<PatientFileData>(json, _options);

                        if (patientData != null)
                        {
                            var patient = new patient
                            {
                                LastName = patientData.LastName,
                                Name = patientData.Name,
                                MiddleName = patientData.MiddleName,
                                Birthday = patientData.Birthday,
                                PhoneNumber = patientData.PhoneNumber,
                                AppointmentStories = patientData.AppointmentStories ?? new ObservableCollection<AppointmentStory>()
                            };

                            patients.Add(patient);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при загрузке файла {file}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке пациентов: {ex.Message}");
            }

            return patients;
        }

        private class DoctorFileData
        {
            public string LastName { get; set; }
            public string FirstName { get; set; }
            public string Patronymic { get; set; }
            public string Specialisation { get; set; }
            public string Password { get; set; }
        }

        private class PatientFileData
        {
            public string LastName { get; set; }
            public string Name { get; set; }
            public string MiddleName { get; set; }
            public string Birthday { get; set; }
            public string PhoneNumber { get; set; }
            public ObservableCollection<AppointmentStory> AppointmentStories { get; set; }
        }
        public static void DeletePatientFile(patient patient)
        {
            try
            {
                string fileName = $"P_{GetPatientId(patient)}.json";
                if (File.Exists(fileName))
                {
                    File.Delete(fileName);
                    SystemInfo.Instance.UpdateCounts();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении файла пациента: {ex.Message}");
            }
        }

        public static void DeleteDoctorFile(Doctor doctor)
        {
            try
            {
                string fileName = $"D_{doctor.Id}.json";
                if (File.Exists(fileName))
                {
                    File.Delete(fileName);
                    SystemInfo.Instance.UpdateCounts();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении файла доктора: {ex.Message}");
            }
        }
    }

    public class SystemInfo : INotifyPropertyChanged
    {
        private static SystemInfo _instance;
        public static SystemInfo Instance => _instance ??= new SystemInfo();

        private int _totalFiles;
        private int _doctorsCount;
        private int _patientsCount;

        public int TotalFiles
        {
            get => _totalFiles;
            set { _totalFiles = value; OnPropertyChanged(nameof(TotalFiles)); }
        }

        public int DoctorsCount
        {
            get => _doctorsCount;
            set { _doctorsCount = value; OnPropertyChanged(nameof(DoctorsCount)); }
        }

        public int PatientsCount
        {
            get => _patientsCount;
            set { _patientsCount = value; OnPropertyChanged(nameof(PatientsCount)); }
        }

        public void UpdateCounts()
        {
            try
            {
                var jsonFiles = Directory.GetFiles(Directory.GetCurrentDirectory(), "*.json");
                TotalFiles = jsonFiles.Length;

                DoctorsCount = jsonFiles.Count(f => Path.GetFileName(f).StartsWith("D_"));

                PatientsCount = jsonFiles.Count(f => Path.GetFileName(f).StartsWith("P_"));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении счетчиков: {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
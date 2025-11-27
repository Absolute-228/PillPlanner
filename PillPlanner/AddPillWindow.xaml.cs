using System;
using System.Data.SQLite;
using System.Windows;
using System.Windows.Controls;

namespace PillPlanner
{
    public partial class AddPillWindow : Window
    {
        private int _userId;

        public AddPillWindow(int userId)
        {
            InitializeComponent();
            _userId = userId;
            cmbDosesPerDay.SelectedIndex = 0; // Значение по умолчанию
            cmbDays.SelectedIndex = 0; // По умолчанию 1 день
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string pillName = txtPillName.Text;
            string dosage = txtDosage.Text;
            string pillTime = txtPillTime.Text;
            DateTime? selectedDate = datePickerPill.SelectedDate;
            int dosesPerDay = int.Parse((cmbDosesPerDay.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "1");
            int daysCount = int.Parse((cmbDays.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "1"); // Получаем количество дней

            // Проверка на обязательные поля
            if (string.IsNullOrWhiteSpace(pillName) ||
                string.IsNullOrWhiteSpace(dosage) ||
                string.IsNullOrWhiteSpace(pillTime) ||
                selectedDate == null)
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка дозировки
            decimal dosageValue;
            if (!decimal.TryParse(dosage, out dosageValue) || dosageValue <= 0)
            {
                MessageBox.Show("Некорректная дозировка!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка времени
            TimeSpan firstTime;
            if (!TimeSpan.TryParse(pillTime, out firstTime))
            {
                MessageBox.Show("Формат времени должен быть HH:mm", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime firstDateTime = selectedDate.Value.Date + firstTime;

            // Проверка даты начала
            if (firstDateTime <= DateTime.Now)
            {
                MessageBox.Show("Нельзя добавить приём в прошлом!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка количества дней
            if (daysCount <= 0)
            {
                MessageBox.Show("Количество дней должно быть положительным!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double hoursInterval = 24.0 / dosesPerDay;

            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    for (int day = 0; day < daysCount; day++)  // Добавляем приёмы на несколько дней
                    {
                        DateTime currentDate = firstDateTime.AddDays(day);
                        for (int i = 0; i < dosesPerDay; i++)
                        {
                            DateTime currentTime = currentDate.AddHours(hoursInterval * i);
                            string query = "INSERT INTO Pills (UserId, PillName, PillDateTime, Dosage) VALUES (@userId, @pillName, @pillDateTime, @dosage)";
                            using (var cmd = new SQLiteCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@userId", _userId);
                                cmd.Parameters.AddWithValue("@pillName", pillName + " (" + dosageValue + " мг)");
                                cmd.Parameters.AddWithValue("@pillDateTime", currentTime.ToString("yyyy-MM-dd HH:mm"));
                                cmd.Parameters.AddWithValue("@dosage", dosage);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                MessageBox.Show($"Добавлено {dosesPerDay * daysCount} приём(ов)!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void txtPillTime_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Пока не используется
        }
    }
}

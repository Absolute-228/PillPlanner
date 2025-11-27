using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Windows;

namespace PillPlanner
{
    public partial class MainWindow : Window
    {
        private int _userId; // Текущий пользователь

        public MainWindow(int userId)
        {
            InitializeComponent();
            _userId = userId;
            LoadReminders();
        }

        private void LoadReminders()
        {
            RemindersListView.Items.Clear();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT PillDateTime, PillName FROM Pills WHERE UserId = @userId ORDER BY PillDateTime";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", _userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string dateTime = reader.GetString(0);
                            string pillName = reader.GetString(1);

                            RemindersListView.Items.Add(new PillReminder
                            {
                                Time = dateTime,
                                PillName = pillName,
                                Dosage = ""
                            });
                        }
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (RemindersListView.SelectedItem is PillReminder selectedReminder)
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM Pills WHERE UserId = @userId AND PillDateTime = @pillDateTime AND PillName = @pillName";
                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", _userId);
                        cmd.Parameters.AddWithValue("@pillDateTime", selectedReminder.Time);
                        cmd.Parameters.AddWithValue("@pillName", selectedReminder.PillName);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadReminders();
                MessageBox.Show("Прием успешно удален", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите напоминание для удаления", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddPillWindow addPillWindow = new AddPillWindow(_userId);
            addPillWindow.Owner = this;
            if (addPillWindow.ShowDialog() == true)
            {
                LoadReminders();
            }
        }

        private void btnStats_Click(object sender, RoutedEventArgs e)
        {
            StatsWindow statsWindow = new StatsWindow(_userId);
            statsWindow.Owner = this;
            statsWindow.ShowDialog();
        }

        private void btnCalendar_Click(object sender, RoutedEventArgs e)
        {
            CalendarWindow calendarWindow = new CalendarWindow(_userId);
            calendarWindow.Owner = this;
            calendarWindow.ShowDialog();
        }
        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

    }
}

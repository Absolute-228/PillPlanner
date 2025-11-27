using System;
using System.Data.SQLite;
using System.Windows;
using System.Collections.Generic;
using System.Linq;

namespace PillPlanner
{
    public partial class StatsWindow : Window
    {
        private int _userId; // ID текущего пользователя

        public StatsWindow(int userId)
        {
            InitializeComponent();
            _userId = userId;
            LoadStats();
        }
        private void LoadStats()
        {
            List<PillReminder> reminders = new List<PillReminder>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT PillDateTime, PillName, Dosage FROM Pills WHERE UserId = @userId ORDER BY PillDateTime";

                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", _userId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reminders.Add(new PillReminder
                            {
                                Time = reader.GetString(0),
                                PillName = reader.GetString(1),
                                Dosage = reader.GetString(2)
                            });
                        }
                    }
                }
            }

            // Обновление статистики
            UpdateStats(reminders);
        }

        // Метод для вычисления и отображения статистики
        private void UpdateStats(List<PillReminder> reminders)
        {
            int totalReminders = reminders.Count;
            lblTotalReminders.Text = $"Общее количество приемов: {totalReminders}";

            var groupedByDate = reminders.GroupBy(r => r.Time.Split(' ')[0]).ToList();  
            double avgRemindersPerDay = groupedByDate.Count > 0 ? (double)totalReminders / groupedByDate.Count : 0;
            lblAvgRemindersPerDay.Text = $"Среднее количество приемов в день: {avgRemindersPerDay:F1}";

            var mostCommonPill = reminders
                .GroupBy(r => r.PillName)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault()?.Key;
            lblMostCommonPill.Text = $"Наиболее часто принимаемое лекарство: {mostCommonPill}";

            var missedReminders = reminders.Where(r => DateTime.Parse(r.Time) < DateTime.Now).Count();
            lblMissedReminders.Text = $"Пропущенные приемы: {missedReminders}";

            StatsListBox.Items.Clear();
            foreach (var reminder in reminders)
            {
                StatsListBox.Items.Add($"{reminder.Time} - {reminder.PillName} ({reminder.Dosage} мг)");
            }
        }
    }
}

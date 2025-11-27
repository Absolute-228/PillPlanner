using System;
using System.Data.SQLite;
using System.Windows;
using System.Windows.Controls;

namespace PillPlanner
{
    public partial class CalendarWindow : Window
    {
        private int _userId;

        public CalendarWindow(int userId)
        {
            InitializeComponent();
            _userId = userId;
            calendarControl.SelectedDate = DateTime.Today;
            LoadAppointments(DateTime.Today);
        }

        private void CalendarControl_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            if (calendarControl.SelectedDate.HasValue)
            {
                DateTime selectedDate = calendarControl.SelectedDate.Value;
                LoadAppointments(selectedDate);
            }
        }

        private void LoadAppointments(DateTime date)
        {
            AppointmentsListBox.Items.Clear();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT PillName, PillDateTime FROM Pills WHERE UserId = @userId AND DATE(PillDateTime) = @date ORDER BY PillDateTime";
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", _userId);
                    cmd.Parameters.AddWithValue("@date", date.ToString("yyyy-MM-dd"));
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string pillName = reader.GetString(0);
                            string pillDateTime = reader.GetString(1);
                            AppointmentsListBox.Items.Add($"{pillDateTime} - {pillName}");
                        }
                    }
                }
            }

            if (AppointmentsListBox.Items.Count == 0)
            {
                AppointmentsListBox.Items.Add("На выбранную дату нет приемов.");
            }
        }
    }
}

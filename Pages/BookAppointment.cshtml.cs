using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace PRMS.Pages
{
    public class BookAppointmentModel : PageModel
    {
        private readonly MySqlConnection _connection;
        public string SuccessMessage { get; set; } = "";
        public string ErrorMessage { get; set; } = "";
        public List<Dictionary<string, object>> Patients { get; set; } = new List<Dictionary<string, object>>();
        public List<Dictionary<string, object>> Doctors { get; set; } = new List<Dictionary<string, object>>();

        public BookAppointmentModel(MySqlConnection connection)
        {
            _connection = connection;
        }

        public void OnGet()
        {
            LoadPatientsAndDoctors();
        }

        private void LoadPatientsAndDoctors()
        {
            try
            {
                _connection.Open();

                MySqlCommand patientCmd = new MySqlCommand("SELECT patient_id, first_name, last_name FROM tblPatient", _connection);
                MySqlDataReader patientReader = patientCmd.ExecuteReader();
                while (patientReader.Read())
                {
                    Patients.Add(new Dictionary<string, object>
                    {
                        ["patient_id"] = patientReader["patient_id"],
                        ["first_name"] = patientReader["first_name"],
                        ["last_name"] = patientReader["last_name"]
                    });
                }
                patientReader.Close();

                MySqlCommand doctorCmd = new MySqlCommand("SELECT doctor_id, first_name, last_name, specialization FROM tblDoctor WHERE is_active=1", _connection);
                MySqlDataReader doctorReader = doctorCmd.ExecuteReader();
                while (doctorReader.Read())
                {
                    Doctors.Add(new Dictionary<string, object>
                    {
                        ["doctor_id"] = doctorReader["doctor_id"],
                        ["first_name"] = doctorReader["first_name"],
                        ["last_name"] = doctorReader["last_name"],
                        ["specialization"] = doctorReader["specialization"]
                    });
                }
                doctorReader.Close();
                _connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading data: " + ex.Message);
            }
        }

        public IActionResult OnPost(
            int patient_id, int doctor_id,
            string appointment_date, string appointment_time,
            string type, string reason)
        {
            try
            {
                _connection.Open();

                string query = @"INSERT INTO tblAppointment 
                    (patient_id, doctor_id, appointment_date, appointment_time, type, reason, status)
                    VALUES 
                    (@patient_id, @doctor_id, @appointment_date, @appointment_time, @type, @reason, 'Scheduled')";

                MySqlCommand cmd = new MySqlCommand(query, _connection);
                cmd.Parameters.AddWithValue("@patient_id", patient_id);
                cmd.Parameters.AddWithValue("@doctor_id", doctor_id);
                cmd.Parameters.AddWithValue("@appointment_date", appointment_date);
                cmd.Parameters.AddWithValue("@appointment_time", appointment_time);
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@reason", string.IsNullOrEmpty(reason) ? null : reason);

                int rowsAffected = cmd.ExecuteNonQuery();
                _connection.Close();

                if (rowsAffected > 0)
                {
                    SuccessMessage = "Appointment booked successfully!";
                }
                else
                {
                    ErrorMessage = "Something went wrong. Please try again.";
                }

                LoadPatientsAndDoctors();
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error: " + ex.Message;
                LoadPatientsAndDoctors();
                return Page();
            }
        }
    }
}
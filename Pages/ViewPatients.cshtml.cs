using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace PRMS.Pages
{
    public class ViewPatientsModel : PageModel
    {
        private readonly MySqlConnection _connection;
        public List<Dictionary<string, object>> Patients { get; set; } = new List<Dictionary<string, object>>();

        public ViewPatientsModel(MySqlConnection connection)
        {
            _connection = connection;
        }

        public void OnGet()
        {
            try
            {
                _connection.Open();

                string query = "SELECT patient_id, first_name, last_name, gender, date_of_birth, blood_group, phone, city, registered_at FROM tblPatient ORDER BY registered_at DESC";

                MySqlCommand cmd = new MySqlCommand(query, _connection);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Dictionary<string, object> patient = new Dictionary<string, object>();
                    patient["patient_id"] = reader["patient_id"];
                    patient["first_name"] = reader["first_name"];
                    patient["last_name"] = reader["last_name"];
                    patient["gender"] = reader["gender"];
                    patient["date_of_birth"] = Convert.ToDateTime(reader["date_of_birth"]).ToString("dd MMM yyyy");
                    patient["blood_group"] = reader["blood_group"] == DBNull.Value ? "" : reader["blood_group"];
                    patient["phone"] = reader["phone"];
                    patient["city"] = reader["city"] == DBNull.Value ? "" : reader["city"];
                    patient["registered_at"] = reader["registered_at"];
                    Patients.Add(patient);
                }

                reader.Close();
                _connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}

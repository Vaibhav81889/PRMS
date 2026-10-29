using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace PRMS.Pages
{
    public class PatientRegistrationModel : PageModel
    {
        private readonly MySqlConnection _connection;
        public string SuccessMessage { get; set; } = "";
        public string ErrorMessage { get; set; } = "";

        public PatientRegistrationModel(MySqlConnection connection)
        {
            _connection = connection;
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost(
            string first_name, string last_name,
            string gender, string date_of_birth,
            string blood_group, string phone,
            string email, string address,
            string city, string state,
            string emergency_contact_name,
            string emergency_contact_phone)
        {
            try
            {
                _connection.Open();

                string query = @"INSERT INTO tblPatient 
                    (first_name, last_name, gender, date_of_birth, 
                     blood_group, phone, email, address, city, state,
                     emergency_contact_name, emergency_contact_phone)
                    VALUES 
                    (@first_name, @last_name, @gender, @date_of_birth,
                     @blood_group, @phone, @email, @address, @city, @state,
                     @emergency_contact_name, @emergency_contact_phone)";

                MySqlCommand cmd = new MySqlCommand(query, _connection);
                cmd.Parameters.AddWithValue("@first_name", first_name);
                cmd.Parameters.AddWithValue("@last_name", last_name);
                cmd.Parameters.AddWithValue("@gender", gender);
                cmd.Parameters.AddWithValue("@date_of_birth", date_of_birth);
                cmd.Parameters.AddWithValue("@blood_group", string.IsNullOrEmpty(blood_group) ? null : blood_group);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@email", string.IsNullOrEmpty(email) ? null : email);
                cmd.Parameters.AddWithValue("@address", string.IsNullOrEmpty(address) ? null : address);
                cmd.Parameters.AddWithValue("@city", string.IsNullOrEmpty(city) ? null : city);
                cmd.Parameters.AddWithValue("@state", string.IsNullOrEmpty(state) ? null : state);
                cmd.Parameters.AddWithValue("@emergency_contact_name", string.IsNullOrEmpty(emergency_contact_name) ? null : emergency_contact_name);
                cmd.Parameters.AddWithValue("@emergency_contact_phone", string.IsNullOrEmpty(emergency_contact_phone) ? null : emergency_contact_phone);

                int rowsAffected = cmd.ExecuteNonQuery();
                _connection.Close();

                if (rowsAffected > 0)
                {
                    SuccessMessage = "Patient registered successfully!";
                }
                else
                {
                    ErrorMessage = "Something went wrong. Please try again.";
                }

                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error: " + ex.Message;
                return Page();
            }
        }
    }
}
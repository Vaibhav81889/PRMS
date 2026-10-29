using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace PRMS.Pages
{
    public class DoctorRegistrationModel : PageModel
    {
        private readonly MySqlConnection _connection;
        public string SuccessMessage { get; set; } = "";
        public string ErrorMessage { get; set; } = "";

        public DoctorRegistrationModel(MySqlConnection connection)
        {
            _connection = connection;
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost(
            string first_name, string last_name,
            string gender, string phone, string email,
            string qualification, string specialization,
            int? experience_years, decimal consultation_fee,
            string available_days)
        {
            try
            {
                _connection.Open();

                string query = @"INSERT INTO tblDoctor 
                    (first_name, last_name, gender, phone, email, 
                     qualification, specialization, experience_years, 
                     consultation_fee, available_days, is_active)
                    VALUES 
                    (@first_name, @last_name, @gender, @phone, @email,
                     @qualification, @specialization, @experience_years,
                     @consultation_fee, @available_days, TRUE)";

                MySqlCommand cmd = new MySqlCommand(query, _connection);
                cmd.Parameters.AddWithValue("@first_name", first_name);
                cmd.Parameters.AddWithValue("@last_name", last_name);
                cmd.Parameters.AddWithValue("@gender", gender);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@qualification", qualification);
                cmd.Parameters.AddWithValue("@specialization", specialization);
                cmd.Parameters.AddWithValue("@experience_years", experience_years ?? 0);
                cmd.Parameters.AddWithValue("@consultation_fee", consultation_fee);
                cmd.Parameters.AddWithValue("@available_days", string.IsNullOrEmpty(available_days) ? null : available_days);

                int rowsAffected = cmd.ExecuteNonQuery();
                _connection.Close();

                if (rowsAffected > 0)
                {
                    SuccessMessage = "Doctor registered successfully!";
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

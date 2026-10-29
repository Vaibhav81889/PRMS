using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace PRMS.Pages
{
    public class LoginModel : PageModel
    {
        private readonly MySqlConnection _connection;
        public string ErrorMessage { get; set; } = "";

        public LoginModel(MySqlConnection connection)
        {
            _connection = connection;
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost(string username, string password)
        {
            try
            {
                _connection.Open();

                string query = "SELECT user_id, role FROM tblUser WHERE username=@username AND password_hash=@password AND is_active=1";

                MySqlCommand cmd = new MySqlCommand(query, _connection);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string role = reader["role"].ToString();
                    int userId = Convert.ToInt32(reader["user_id"]);

                    reader.Close();
                    _connection.Close();

                    // Redirect based on role
                    if (role == "admin")
                        return RedirectToPage("/AdminDashboard");
                    else if (role == "doctor")
                        return RedirectToPage("/DoctorDashboard");
                    else if (role == "patient")
                        return RedirectToPage("/PatientDashboard");
                    else if (role == "employee")
                        return RedirectToPage("/EmployeeDashboard");
                }

                reader.Close();
                _connection.Close();
                ErrorMessage = "Invalid username or password. Please try again.";
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Connection error: " + ex.Message;
                return Page();
            }
        }
    }
}

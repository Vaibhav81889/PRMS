using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace PRMS.Pages
{
    public class LoginModel : PageModel
    {
        private readonly MySqlConnection _connection;
        private readonly ILogger<LoginModel> _logger;
        public string ErrorMessage { get; set; } = "";

        public LoginModel(MySqlConnection connection, ILogger<LoginModel> logger)
        {
            _connection = connection;
            _logger = logger;
        }

        public void OnGet() { }

        public IActionResult OnPost(string username, string password)
        {
            try
            {
                _connection.Open();

                int userId = 0;
                string role = "";
                string storedHash = "";

                using (var cmd = new MySqlCommand(
                    "SELECT user_id, role, password_hash FROM tblUser WHERE username=@username AND is_active=1",
                    _connection))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    using var reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        userId = Convert.ToInt32(reader["user_id"]);
                        role = reader["role"].ToString() ?? "";
                        storedHash = reader["password_hash"].ToString() ?? "";
                    }
                }

                bool valid = false;
                if (userId != 0)
                {
                    if (storedHash.StartsWith("$2"))
                    {
                        valid = BCrypt.Net.BCrypt.Verify(password, storedHash);
                    }
                    else if (storedHash == password)
                    {
                        // Legacy plain-text password: accept once, then upgrade to a hash
                        valid = true;
                        using var upd = new MySqlCommand(
                            "UPDATE tblUser SET password_hash=@h WHERE user_id=@id", _connection);
                        upd.Parameters.AddWithValue("@h", BCrypt.Net.BCrypt.HashPassword(password));
                        upd.Parameters.AddWithValue("@id", userId);
                        upd.ExecuteNonQuery();
                        _logger.LogInformation("Upgraded password hash for user {UserId}", userId);
                    }
                }

                _connection.Close();

                if (!valid)
                {
                    _logger.LogWarning("Failed login for username {Username}", username);
                    ErrorMessage = "Invalid username or password. Please try again.";
                    return Page();
                }

                return role switch
                {
                    "admin" => RedirectToPage("/AdminDashboard"),
                    "doctor" => RedirectToPage("/DoctorDashboard"),
                    "patient" => RedirectToPage("/PatientDashboard"),
                    "employee" => RedirectToPage("/EmployeeDashboard"),
                    _ => Page()
                };
            }
            catch (Exception ex)
            {
                if (_connection.State == System.Data.ConnectionState.Open) _connection.Close();
                _logger.LogError(ex, "Login error");
                ErrorMessage = "Something went wrong. Please try again.";
                return Page();
            }
        }
    }
}
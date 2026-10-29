using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace PRMS.Pages
{
    public class PayBillModel : PageModel
    {
        private readonly MySqlConnection _connection;
        public string SuccessMessage { get; set; } = "";
        public string ErrorMessage { get; set; } = "";
        public List<Dictionary<string, object>> Bills { get; set; } = new List<Dictionary<string, object>>();

        private readonly ILogger<PayBillModel> _logger;

        public PayBillModel(MySqlConnection connection, ILogger<PayBillModel> logger)
        {
            _connection = connection;
            _logger = logger;
        }

        public void OnGet()
        {
            LoadBills();
        }

        private void LoadBills()
        {
            Bills.Clear();
            try
            {
                _connection.Open();
                MySqlCommand cmd = new MySqlCommand(@"SELECT b.billing_id, b.total_amount, p.first_name, p.last_name
                    FROM tblBilling b JOIN tblPatient p ON b.patient_id = p.patient_id
                    WHERE b.payment_status <> 'Paid' ORDER BY b.bill_date DESC", _connection);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Bills.Add(new Dictionary<string, object>
                    {
                        ["billing_id"] = reader["billing_id"],
                        ["total_amount"] = reader["total_amount"],
                        ["patient_name"] = reader["first_name"] + " " + reader["last_name"]
                    });
                }
                reader.Close();
                _connection.Close();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error: " + ex.Message;
            }
        }

        public IActionResult OnPost(int billing_id, string payment_mode)
        {
            try
            {
                _connection.Open();
                MySqlCommand cmd = new MySqlCommand(@"UPDATE tblBilling
                    SET payment_status = 'Paid', payment_mode = @mode, payment_date = NOW()
                    WHERE billing_id = @id", _connection);
                cmd.Parameters.AddWithValue("@mode", payment_mode);
                cmd.Parameters.AddWithValue("@id", billing_id);
                int rows = cmd.ExecuteNonQuery();
                _connection.Close();
                SuccessMessage = rows > 0 ? "Payment recorded successfully!" : "Bill not found.";
                _logger.LogInformation("Payment recorded for bill {BillingId} via {Mode}, rows {Rows}", billing_id, payment_mode, rows);
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error: " + ex.Message;
            }
            LoadBills();
            return Page();
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace PRMS.Pages
{
    public class GenerateBillingModel : PageModel
    {
        private readonly MySqlConnection _connection;
        public string SuccessMessage { get; set; } = "";
        public string ErrorMessage { get; set; } = "";
        public List<Dictionary<string, object>> Patients { get; set; } = new List<Dictionary<string, object>>();

        private readonly ILogger<GenerateBillingModel> _logger;

        public GenerateBillingModel(MySqlConnection connection, ILogger<GenerateBillingModel> logger)
        {
            _connection = connection;
            _logger = logger;
        }

        public void OnGet()
        {
            LoadPatients();
        }

        private void LoadPatients()
        {
            try
            {
                _connection.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT patient_id, first_name, last_name FROM tblPatient", _connection);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Patients.Add(new Dictionary<string, object>
                    {
                        ["patient_id"] = reader["patient_id"],
                        ["first_name"] = reader["first_name"],
                        ["last_name"] = reader["last_name"]
                    });
                }
                reader.Close();
                _connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading patients: " + ex.Message);
            }
        }

        public IActionResult OnPost(
            int patient_id,
            decimal consultation_fee, decimal test_charges,
            decimal medicine_charges, decimal room_charges,
            decimal discount, decimal tax, string payment_mode)
        {
            try
            {
                decimal subtotal = BillingCalculator.CalculateSubtotal(consultation_fee, test_charges, medicine_charges, room_charges);
                decimal totalAmount = BillingCalculator.CalculateTotal(subtotal, discount, tax);

                _connection.Open();

                // Insert into tblBilling (master)
                string billingQuery = @"INSERT INTO tblBilling 
                    (patient_id, subtotal, discount, tax, total_amount, payment_status, payment_mode)
                    VALUES 
                    (@patient_id, @subtotal, @discount, @tax, @total_amount, 'Pending', @payment_mode)";

                MySqlCommand billingCmd = new MySqlCommand(billingQuery, _connection);
                billingCmd.Parameters.AddWithValue("@patient_id", patient_id);
                billingCmd.Parameters.AddWithValue("@subtotal", subtotal);
                billingCmd.Parameters.AddWithValue("@discount", discount);
                billingCmd.Parameters.AddWithValue("@tax", tax);
                billingCmd.Parameters.AddWithValue("@total_amount", totalAmount);
                billingCmd.Parameters.AddWithValue("@payment_mode", payment_mode);
                billingCmd.ExecuteNonQuery();

                // Get the new billing_id
                long billingId = billingCmd.LastInsertedId;

                // Insert line items into tblBillingItem
                InsertBillingItem(billingId, "Consultation", "Doctor Consultation Fee", consultation_fee);
                InsertBillingItem(billingId, "Test", "Diagnostic Test Charges", test_charges);
                InsertBillingItem(billingId, "Medicine", "Medicine Charges", medicine_charges);
                InsertBillingItem(billingId, "Room", "Room Charges", room_charges);

                _connection.Close();

                SuccessMessage = $"Bill generated successfully! Total Amount: ₹{totalAmount}";
                _logger.LogInformation("Bill generated for patient {PatientId}, total {Total}", patient_id, totalAmount);
                LoadPatients();
                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error: " + ex.Message;
                LoadPatients();
                return Page();
            }
        }

        private void InsertBillingItem(long billingId, string itemType, string description, decimal amount)
        {
            if (amount <= 0) return;

            string query = @"INSERT INTO tblBillingItem 
                (billing_id, item_type, item_description, quantity, unit_price, line_total)
                VALUES (@billing_id, @item_type, @description, 1, @amount, @amount)";

            MySqlCommand cmd = new MySqlCommand(query, _connection);
            cmd.Parameters.AddWithValue("@billing_id", billingId);
            cmd.Parameters.AddWithValue("@item_type", itemType);
            cmd.Parameters.AddWithValue("@description", description);
            cmd.Parameters.AddWithValue("@amount", amount);
            cmd.ExecuteNonQuery();
        }
    }
}

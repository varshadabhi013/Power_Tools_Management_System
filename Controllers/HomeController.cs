using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;

namespace Power_Tools_Management_System.Controllers
{
    public class HomeController : Controller
    {
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=powertools_management_system;Trusted_Connection=True;";

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("Login", "Admin");
            }
            int totalTools = 0;
            int availableTools = 0;
            int issuedTools = 0;
            int maintenanceTools = 0;

            decimal totalIncome = 0;
            int pendingPayments = 0;
            int totalPayments = 0;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // 🔧 Tools Data
                SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Tools", con);
                totalTools = (int)cmd1.ExecuteScalar();

                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Tools WHERE Status='Available'", con);
                availableTools = (int)cmd2.ExecuteScalar();

                SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM ToolIssues WHERE Status='Not Returned'", con);
                issuedTools = (int)cmd3.ExecuteScalar();

                SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Maintenance WHERE Status='In Progress'", con);
                maintenanceTools = (int)cmd4.ExecuteScalar();

                // 💰 Payment Data

                // Total Income (only Paid)
                SqlCommand cmd5 = new SqlCommand("SELECT ISNULL(SUM(Amount),0) FROM Payments WHERE PaymentStatus='Paid'", con);
                totalIncome = Convert.ToDecimal(cmd5.ExecuteScalar());

                // Pending Payments
                SqlCommand cmd6 = new SqlCommand("SELECT COUNT(*) FROM Payments WHERE PaymentStatus='Pending'", con);
                pendingPayments = (int)cmd6.ExecuteScalar();

                // Total Payments
                SqlCommand cmd7 = new SqlCommand("SELECT COUNT(*) FROM Payments", con);
                totalPayments = (int)cmd7.ExecuteScalar();
            }

            // 🔧 Tools ViewBag
            ViewBag.TotalTools = totalTools;
            ViewBag.AvailableTools = availableTools;
            ViewBag.IssuedTools = issuedTools;
            ViewBag.MaintenanceTools = maintenanceTools;

            // 💰 Payment ViewBag
            ViewBag.TotalIncome = totalIncome;
            ViewBag.PendingPayments = pendingPayments;
            ViewBag.TotalPayments = totalPayments;

            return View();
        }
    }
}
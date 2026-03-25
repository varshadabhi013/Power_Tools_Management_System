using Microsoft.AspNetCore.Mvc;
using Power_Tools_Management_System.Models;
using System.Data.SqlClient;

namespace Power_Tools_Management_System.Controllers
{
    public class AdminController : Controller
    {
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=powertools_management_system;Trusted_Connection=True;";

        // 🔐 LOGIN PAGE
        public IActionResult Login()
        {
            return View();
        }

        // 🔐 LOGIN CHECK
        [HttpPost]
        public IActionResult Login(Admin model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT * FROM Admins 
                                 WHERE Username=@Username AND PasswordHash=@Password";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", model.Username);
                cmd.Parameters.AddWithValue("@Password", model.PasswordHash);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    // ✅ Session Set
                    HttpContext.Session.SetString("Admin", model.Username);

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Error = "Invalid Username or Password";
                }
            }

            return View(model);
        }

        // 🔓 LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
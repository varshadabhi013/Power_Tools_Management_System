using Microsoft.AspNetCore.Mvc;
using Power_Tools_Management_System.Models;
using System.Data;
using System.Data.SqlClient;

namespace Power_Tools_Management_System.Controllers
{
    public class ToolsController : Controller
    {
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=powertools_management_system;Trusted_Connection=True;";

        // 📋 LIST
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("Login", "Admin");
            }
            DataTable table = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Tools";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(table);
            }

            return View("Tools_List", table);
        }

        // ➕ ADD / EDIT
        public IActionResult ToolsAddEdit(int? ToolId)
        {
            Tool model = new Tool();

            if (ToolId != null)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Tools WHERE ToolId=@ToolId";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ToolId", ToolId);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        model.ToolId = Convert.ToInt32(dr["ToolId"]);
                        model.ToolName = dr["ToolName"].ToString();
                        model.Brand = dr["Brand"].ToString();
                        model.Price = Convert.ToDecimal(dr["Price"]);
                        model.Quantity = Convert.ToInt32(dr["Quantity"]);
                        model.Status = dr["Status"].ToString();
                        model.Description = dr["Description"].ToString();

                        if (dr["PurchaseDate"] != DBNull.Value)
                            model.PurchaseDate = Convert.ToDateTime(dr["PurchaseDate"]);
                    }
                }
            }

            return View("ToolsAddEdit", model);
        }

        // 💾 SAVE
        [HttpPost]
        public IActionResult Save(Tool model)
        {
            if (!ModelState.IsValid)
            {
                return View("ToolsAddEdit", model);
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                if (model.ToolId == 0)
                {
                    string query = @"INSERT INTO Tools 
                    (ToolName, Brand, PurchaseDate, Price, Quantity, Status, Description) 
                    VALUES (@ToolName, @Brand, @PurchaseDate, @Price, @Quantity, @Status, @Description)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@ToolName", model.ToolName);
                    cmd.Parameters.AddWithValue("@Brand", model.Brand ?? "");
                    cmd.Parameters.AddWithValue("@PurchaseDate", (object)model.PurchaseDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Price", model.Price);
                    cmd.Parameters.AddWithValue("@Quantity", model.Quantity);
                    cmd.Parameters.AddWithValue("@Status", model.Status);
                    cmd.Parameters.AddWithValue("@Description", model.Description ?? "");

                    cmd.ExecuteNonQuery();
                }
                else
                {
                    string query = @"UPDATE Tools SET 
                        ToolName=@ToolName,
                        Brand=@Brand,
                        PurchaseDate=@PurchaseDate,
                        Price=@Price,
                        Quantity=@Quantity,
                        Status=@Status,
                        Description=@Description
                        WHERE ToolId=@ToolId";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@ToolId", model.ToolId);
                    cmd.Parameters.AddWithValue("@ToolName", model.ToolName);
                    cmd.Parameters.AddWithValue("@Brand", model.Brand ?? "");
                    cmd.Parameters.AddWithValue("@PurchaseDate", (object)model.PurchaseDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Price", model.Price);
                    cmd.Parameters.AddWithValue("@Quantity", model.Quantity);
                    cmd.Parameters.AddWithValue("@Status", model.Status);
                    cmd.Parameters.AddWithValue("@Description", model.Description ?? "");

                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToAction("Index");
        }

        // 🗑 SAFE DELETE (NO ERROR)
        public IActionResult Delete(int ToolId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // 🔍 Check ToolIssues
                string issueCheck = "SELECT COUNT(*) FROM ToolIssues WHERE ToolId=@ToolId AND Status='Not Returned'";
                SqlCommand cmd1 = new SqlCommand(issueCheck, con);
                cmd1.Parameters.AddWithValue("@ToolId", ToolId);
                int issueCount = (int)cmd1.ExecuteScalar();

                if (issueCount > 0)
                {
                    TempData["Error"] = "Tool is currently issued. Cannot delete!";
                    return RedirectToAction("Index");
                }

                // 🔍 Check Maintenance
                string maintenanceCheck = "SELECT COUNT(*) FROM Maintenance WHERE ToolId=@ToolId";
                SqlCommand cmd2 = new SqlCommand(maintenanceCheck, con);
                cmd2.Parameters.AddWithValue("@ToolId", ToolId);
                int maintenanceCount = (int)cmd2.ExecuteScalar();

                if (maintenanceCount > 0)
                {
                    TempData["Error"] = "Tool is under maintenance. Cannot delete!";
                    return RedirectToAction("Index");
                }

                // ✅ Safe Delete
                string deleteQuery = "DELETE FROM Tools WHERE ToolId=@ToolId";
                SqlCommand cmd = new SqlCommand(deleteQuery, con);
                cmd.Parameters.AddWithValue("@ToolId", ToolId);
                cmd.ExecuteNonQuery();
            }

            TempData["Success"] = "Tool deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
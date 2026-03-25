using Microsoft.AspNetCore.Mvc;
using Power_Tools_Management_System.Models;
using System.Data;
using System.Data.SqlClient;

namespace Power_Tools_Management_System.Controllers
{
    public class MaintenanceController : Controller
    {
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=powertools_management_system;Trusted_Connection=True;";

        // 🔽 Load Tool Dropdown
        private void LoadToolList()
        {
            List<Tool> list = new List<Tool>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT ToolId, ToolName FROM Tools";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Tool
                    {
                        ToolId = Convert.ToInt32(dr["ToolId"]),
                        ToolName = dr["ToolName"].ToString()
                    });
                }
            }

            ViewBag.ToolList = list;
        }

        // 📋 LIST
        public IActionResult Index()
        {
            DataTable table = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT M.*, T.ToolName 
                                 FROM Maintenance M
                                 LEFT JOIN Tools T ON M.ToolId = T.ToolId";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(table);
            }

            return View("Maintenance_List", table);
        }

        // ➕ ADD / EDIT
        public IActionResult MaintenanceAddEdit(int? MaintenanceId)
        {
            LoadToolList();

            Maintenance model = new Maintenance();

            if (MaintenanceId != null)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Maintenance WHERE MaintenanceId=@Id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Id", MaintenanceId);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        model.MaintenanceId = Convert.ToInt32(dr["MaintenanceId"]);
                        model.ToolId = dr["ToolId"] as int?;
                        model.ProblemDescription = dr["ProblemDescription"].ToString();
                        model.Status = dr["Status"].ToString();

                        if (dr["StartDate"] != DBNull.Value)
                            model.StartDate = Convert.ToDateTime(dr["StartDate"]);

                        if (dr["EndDate"] != DBNull.Value)
                            model.EndDate = Convert.ToDateTime(dr["EndDate"]);

                        if (dr["Cost"] != DBNull.Value)
                            model.Cost = Convert.ToDecimal(dr["Cost"]);
                    }
                }
            }

            return View("MaintenanceAddEdit", model);
        }

        // 💾 SAVE
        [HttpPost]
        public IActionResult Save(Maintenance model)
        {
            if (!ModelState.IsValid)
            {
                LoadToolList();
                return View("MaintenanceAddEdit", model);
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                if (model.MaintenanceId == 0)
                {
                    string query = @"INSERT INTO Maintenance
                    (ToolId, ProblemDescription, StartDate, EndDate, Cost, Status)
                    VALUES (@ToolId, @ProblemDescription, @StartDate, @EndDate, @Cost, @Status)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@ToolId", model.ToolId);
                    cmd.Parameters.AddWithValue("@ProblemDescription", model.ProblemDescription);
                    cmd.Parameters.AddWithValue("@StartDate", model.StartDate);
                    cmd.Parameters.AddWithValue("@EndDate", (object)model.EndDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Cost", (object)model.Cost ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", model.Status);

                    cmd.ExecuteNonQuery();
                }
                else
                {
                    string query = @"UPDATE Maintenance SET
                        ToolId=@ToolId,
                        ProblemDescription=@ProblemDescription,
                        StartDate=@StartDate,
                        EndDate=@EndDate,
                        Cost=@Cost,
                        Status=@Status
                        WHERE MaintenanceId=@Id";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@Id", model.MaintenanceId);
                    cmd.Parameters.AddWithValue("@ToolId", model.ToolId);
                    cmd.Parameters.AddWithValue("@ProblemDescription", model.ProblemDescription);
                    cmd.Parameters.AddWithValue("@StartDate", model.StartDate);
                    cmd.Parameters.AddWithValue("@EndDate", (object)model.EndDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Cost", (object)model.Cost ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Status", model.Status);

                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToAction("Index");
        }

        // 🗑 DELETE
        public IActionResult Delete(int MaintenanceId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Maintenance WHERE MaintenanceId=@Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", MaintenanceId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}
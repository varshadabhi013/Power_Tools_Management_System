using Microsoft.AspNetCore.Mvc;
using Power_Tools_Management_System.Models;
using System.Data;
using System.Data.SqlClient;

namespace Power_Tools_Management_System.Controllers
{
    public class ToolIssuesController : Controller
    {
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=powertools_management_system;Trusted_Connection=True;";

        // 🔽 Load Tools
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
            if (HttpContext.Session.GetString("Admin") == null)
            {
                return RedirectToAction("Login", "Admin");
            }
            DataTable table = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT TI.*, T.ToolName 
                                 FROM ToolIssues TI
                                 LEFT JOIN Tools T ON TI.ToolId = T.ToolId";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(table);
            }

            return View("ToolIssues_List", table);
        }

        // ➕ ADD / EDIT
        public IActionResult ToolIssuesAddEdit(int? IssueId)
        {
            LoadToolList();
            ToolIssue model = new ToolIssue();

            if (IssueId != null)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM ToolIssues WHERE IssueId=@IssueId";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@IssueId", IssueId);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        model.IssueId = Convert.ToInt32(dr["IssueId"]);
                        model.ToolId = Convert.ToInt32(dr["ToolId"]);
                        model.IssuedTo = dr["IssuedTo"].ToString();
                        model.Status = dr["Status"].ToString();

                        if (dr["IssueDate"] != DBNull.Value)
                            model.IssueDate = Convert.ToDateTime(dr["IssueDate"]);

                        if (dr["ReturnDate"] != DBNull.Value)
                            model.ReturnDate = Convert.ToDateTime(dr["ReturnDate"]);
                    }
                }
            }

            return View("ToolIssuesAddEdit", model);
        }

        // 💾 SAVE
        [HttpPost]
        [HttpPost]
        public IActionResult Save(ToolIssue model)
        {
            if (!ModelState.IsValid)
            {
                LoadToolList();
                return View("ToolIssuesAddEdit", model);
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // ➕ INSERT
                if (model.IssueId == 0)
                {
                    string query = @"INSERT INTO ToolIssues 
            (ToolId, IssuedTo, IssueDate, Status)
            VALUES (@ToolId, @IssuedTo, @IssueDate, 'Not Returned')";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@ToolId", model.ToolId);
                    cmd.Parameters.AddWithValue("@IssuedTo", model.IssuedTo);
                    cmd.Parameters.AddWithValue("@IssueDate", model.IssueDate);

                    cmd.ExecuteNonQuery();

                    // 🔥 GET LAST INSERTED ISSUE ID
                    SqlCommand getIdCmd = new SqlCommand("SELECT MAX(IssueId) FROM ToolIssues", con);
                    int issueId = (int)getIdCmd.ExecuteScalar();

                    // 🔥 AUTO PAYMENT INSERT
                    string paymentQuery = @"INSERT INTO Payments
            (IssueId, ToolId, IssuedTo, Amount, PaymentMethod, PaymentStatus, PaymentDate, Description)
            VALUES
            (@IssueId, @ToolId, @IssuedTo, 0, 'Cash', 'Pending', GETDATE(), 'Auto Created')";

                    SqlCommand paymentCmd = new SqlCommand(paymentQuery, con);

                    paymentCmd.Parameters.AddWithValue("@IssueId", issueId);
                    paymentCmd.Parameters.AddWithValue("@ToolId", model.ToolId);
                    paymentCmd.Parameters.AddWithValue("@IssuedTo", model.IssuedTo);

                    paymentCmd.ExecuteNonQuery();
                }
                else
                {
                    // ✏ UPDATE
                    string query = @"UPDATE ToolIssues SET
                ToolId=@ToolId,
                IssuedTo=@IssuedTo,
                IssueDate=@IssueDate
                WHERE IssueId=@IssueId";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@IssueId", model.IssueId);
                    cmd.Parameters.AddWithValue("@ToolId", model.ToolId);
                    cmd.Parameters.AddWithValue("@IssuedTo", model.IssuedTo);
                    cmd.Parameters.AddWithValue("@IssueDate", model.IssueDate);

                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToAction("Index");
        }
        // 🔄 RETURN TOOL
        public IActionResult ReturnTool(int IssueId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"UPDATE ToolIssues 
                                 SET Status='Returned', ReturnDate=GETDATE() 
                                 WHERE IssueId=@IssueId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IssueId", IssueId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        // 🗑 DELETE
        public IActionResult Delete(int IssueId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM ToolIssues WHERE IssueId=@IssueId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@IssueId", IssueId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Power_Tools_Management_System.Models;
using System.Data;
using System.Data.SqlClient;

namespace Power_Tools_Management_System.Controllers
{
    public class PaymentController : Controller
    {
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=powertools_management_system;Trusted_Connection=True;";

        // 🔽 Load Issue Dropdown
        private void LoadIssueList()
        {
            List<dynamic> list = new List<dynamic>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT TI.IssueId, TI.IssuedTo, T.ToolName
                                 FROM ToolIssues TI
                                 LEFT JOIN Tools T ON TI.ToolId = T.ToolId";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new
                    {
                        IssueId = Convert.ToInt32(dr["IssueId"]),
                        Name = dr["IssuedTo"].ToString(),
                        ToolName = dr["ToolName"].ToString()
                    });
                }
            }

            ViewBag.IssueList = list;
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
                string query = @"SELECT P.*, T.ToolName 
                                 FROM Payments P
                                 LEFT JOIN Tools T ON P.ToolId = T.ToolId
                                 ORDER BY P.PaymentId DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(table);
            }

            return View("Payment_List", table);
        }

        // ➕ ADD / EDIT
        public IActionResult PaymentAddEdit(int? PaymentId)
        {
            LoadIssueList();

            Payment model = new Payment();

            if (PaymentId != null)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Payments WHERE PaymentId=@PaymentId";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@PaymentId", PaymentId);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        model.PaymentId = Convert.ToInt32(dr["PaymentId"]);
                        model.IssueId = dr["IssueId"] as int?;
                        model.ToolId = dr["ToolId"] as int?;
                        model.IssuedTo = dr["IssuedTo"].ToString();
                        model.Amount = Convert.ToDecimal(dr["Amount"]);
                        model.PaymentStatus = dr["PaymentStatus"].ToString();

                        if (dr["PaymentDate"] != DBNull.Value)
                            model.PaymentDate = Convert.ToDateTime(dr["PaymentDate"]);

                        model.Description = dr["Description"].ToString();
                    }
                }
            }

            return View("PaymentAddEdit", model);
        }

        // 💾 SAVE
        [HttpPost]
        public IActionResult Save(Payment model)
        {
            if (!ModelState.IsValid)
            {
                LoadIssueList();
                return View("PaymentAddEdit", model);
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                if (model.PaymentId == 0)
                {
                    string query = @"INSERT INTO Payments 
                    (IssueId, ToolId, IssuedTo, Amount, PaymentMethod, PaymentStatus, PaymentDate, Description)
                    VALUES
                    (@IssueId, @ToolId, @IssuedTo, @Amount, 'Cash', @PaymentStatus, @PaymentDate, @Description)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@IssueId", model.IssueId);
                    cmd.Parameters.AddWithValue("@ToolId", model.ToolId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@IssuedTo", model.IssuedTo);
                    cmd.Parameters.AddWithValue("@Amount", model.Amount);
                    cmd.Parameters.AddWithValue("@PaymentStatus", model.PaymentStatus);
                    cmd.Parameters.AddWithValue("@PaymentDate", model.PaymentDate);
                    cmd.Parameters.AddWithValue("@Description", model.Description ?? "");

                    cmd.ExecuteNonQuery();
                }
                else
                {
                    string query = @"UPDATE Payments SET
                        IssueId=@IssueId,
                        IssuedTo=@IssuedTo,
                        Amount=@Amount,
                        PaymentStatus=@PaymentStatus,
                        PaymentDate=@PaymentDate,
                        Description=@Description
                        WHERE PaymentId=@PaymentId";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@PaymentId", model.PaymentId);
                    cmd.Parameters.AddWithValue("@IssueId", model.IssueId);
                    cmd.Parameters.AddWithValue("@IssuedTo", model.IssuedTo);
                    cmd.Parameters.AddWithValue("@Amount", model.Amount);
                    cmd.Parameters.AddWithValue("@PaymentStatus", model.PaymentStatus);
                    cmd.Parameters.AddWithValue("@PaymentDate", model.PaymentDate);
                    cmd.Parameters.AddWithValue("@Description", model.Description ?? "");

                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToAction("Index");
        }

        // 🗑 DELETE
        public IActionResult Delete(int PaymentId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Payments WHERE PaymentId=@PaymentId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@PaymentId", PaymentId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}
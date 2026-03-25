using System.ComponentModel.DataAnnotations;

namespace Power_Tools_Management_System.Models
{
    public class ToolIssue
    {
        public int IssueId { get; set; }

        [Required(ErrorMessage = "Tool is required")]
        public int? ToolId { get; set; }

        [Required(ErrorMessage = "Issued To is required")]
        public string IssuedTo { get; set; }

        [Required(ErrorMessage = "Issue Date is required")]
        public DateTime? IssueDate { get; set; }   // ✅ FIXED

        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; }

        public DateTime? ReturnDate { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace Power_Tools_Management_System.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        [Required(ErrorMessage = "Select Issue")]
        public int? IssueId { get; set; }

        public int? ToolId { get; set; }

        [Required(ErrorMessage = "Enter Name")]
        public string IssuedTo { get; set; }

        [Required(ErrorMessage = "Amount required")]
        public decimal? Amount { get; set; }

        // 🔥 FIX: Only CASH
        public string PaymentMethod { get; set; } = "Cash";

        [Required(ErrorMessage = "Select Status")]
        public string PaymentStatus { get; set; }

        [Required(ErrorMessage = "Select Date")]
        public DateTime? PaymentDate { get; set; }

        public string? Description { get; set; }
    }
}
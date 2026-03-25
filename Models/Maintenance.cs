using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Power_Tools_Management_System.Models
{
    public class Maintenance
    {
        public int MaintenanceId { get; set; }

        [Required(ErrorMessage = "Tool is required")]
        [DisplayName("Tool")]
        public int? ToolId { get; set; }

        [Required(ErrorMessage = "Problem Description is required")]
        [DisplayName("Problem Description")]
        [MaxLength(255)]
        public string ProblemDescription { get; set; }

        [Required(ErrorMessage = "Start Date is required")]
        [DisplayName("Start Date")]
        public DateTime? StartDate { get; set; }

        [DisplayName("End Date")]
        public DateTime? EndDate { get; set; }

        [DisplayName("Cost")]
        public decimal? Cost { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
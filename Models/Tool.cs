using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Power_Tools_Management_System.Models
{
    public class Tool
    {
        public int ToolId { get; set; }

        [Required(ErrorMessage = "Tool name is required.")]
        [DisplayName("Tool Name")]
        [MaxLength(150)]
        public string ToolName { get; set; }

        [DisplayName("Category")]
        public int? CategoryId { get; set; }

        [DisplayName("Brand")]
        [MaxLength(100)]
        public string? Brand { get; set; }

        [Required(ErrorMessage = "Purchase date is required.")]
        [DisplayName("Purchase Date")]
        public DateTime? PurchaseDate { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [DisplayName("Price")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [DisplayName("Quantity")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        [DisplayName("Status")]
        [MaxLength(50)]
        public string Status { get; set; }

        [DisplayName("Description")]
        [MaxLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
        public string? Description { get; set; }

        [DisplayName("Image")]
        public string? ImagePath { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
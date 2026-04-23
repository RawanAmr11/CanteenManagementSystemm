using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen_Order_M.Models
{
    public class Staff
    {
        [Key]
        public int StaffId { get; set; }
        [Required]
        public string StaffName { get; set; }
        [Required]
        public string JobTitle { get; set; }
        [Required, StringLength(11, ErrorMessage = "Phone Number Must be exactly 11 digits.")]
        public string PhoneNumber { get; set; }
        [Required]
        public string Status { get; set; }

        [ForeignKey("CreatedByUserId")]
        public int CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; }
    }
}

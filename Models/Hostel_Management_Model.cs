using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace MR_Practical_Test.Models
{
    public class Hostel_Management_Model
    {
        
       
        [Key]
        public int AllocationId { get; set; }

        [Required]
        public string StudentId { get; set; }  

        [Required]
        [RegularExpression("A|B|C", ErrorMessage = "Hostel Name must be A, B or C")]
        public string HostelName { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Room number must be a positive integer")]
        public int RoomNo { get; set; }

        [Required]
        [Range(1, 3, ErrorMessage = "Bed number must be 1, 2 or 3")]
        public int BedNo { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime AllocationDate { get; set; }

        [Required]
        public bool IsActive { get; set; }
    }

}

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFAssignment1
{
    public class Department
    {
        [Key]
        public int DeptId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        public int Ins_ID { get; set; }

        [Column(TypeName = "date")]
        public DateTime HiringDate { get; set; }
    }
}

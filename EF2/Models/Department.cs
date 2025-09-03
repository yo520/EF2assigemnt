using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF2.Models
{
    [Table("Department")]
    public class Department
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        public DateTime HiringDate { get; set; }

        public Instructor Inst { get; set; }
        [ForeignKey("Inst")]
        public int InstId { get; set; }


    }
}

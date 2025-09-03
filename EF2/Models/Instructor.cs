using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF2.Models
{
    [Table("Instructor")]
    public class Instructor
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
        public int Salary { get; set; }
        public int Bonus { get; set; }
        public string? Address { get; set; }
        public int Hours_Rate { get; set; }


        public Department Dept { get; set; }

    }
}

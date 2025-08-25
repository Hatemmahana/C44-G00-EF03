using C44_G00_EF03.Database.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace C44_G00_EF03
{
    internal class Instructor
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set;}
        [Required]
        [Column(TypeName ="decimal(10,2)")]
        [MinLength(1)]
        public decimal Salary {  get; set; }
        
        [MaxLength(150)]
        public string Address { get; set; }
        [Column(TypeName = "decimal(10,2)")]
        [MinLength(1)]
        [DefaultValue(0)]
        public decimal HourRateBouns { get; set; }
        public ICollection<Course_Inst> course_Inst { get; set; } = new HashSet<Course_Inst>();


    }
}

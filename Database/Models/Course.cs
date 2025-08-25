using C44_G00_EF03.Database.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G00_EF03
{
    internal class Course
    {
        public int Id { get; set; }
        [Required]
        [MinLength(1)]
        public int Duration { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name {  get; set; }
        [MaxLength(255)]
        public string Description { get; set; }

        public Topic Have { get; set; }
        [ForeignKey(nameof(Have))]
        public int Top_ID { get; set; }
        public ICollection<Stud_Course> Stud_Course { get; set; } = new HashSet<Stud_Course>();
        public ICollection<Course_Inst> course_Inst { get; set; } = new HashSet<Course_Inst>();


    }
}

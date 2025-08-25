using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G00_EF03.Database.Models
{
    [PrimaryKey(nameof(Course_ID),nameof(stud_ID))]
    internal class Stud_Course
    {
        public Course course { get; set; }
        [ForeignKey(nameof(course))]
        public int Course_ID { get; set; }
        public Student student { get; set; }
        [ForeignKey(nameof(student))]
        public int stud_ID { get; set; }
        public int Grade { get; set; }



    }
}

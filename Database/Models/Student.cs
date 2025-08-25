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
    internal class Student
    {
        public int Id { get; set; }
        [MaxLength(50,ErrorMessage ="invalid")]
        [Required]
       public string Fname { get; set; }
        [MaxLength(50, ErrorMessage = "invalid")]
        [Required]
        public string Lname { get; set; }
        [MaxLength(150, ErrorMessage = "invalid")]
        public string Address { get; set; }
        [Range(18,60)]
        public int Age { get; set; }
        public Department StudentInDep { get; set; } 
        
        [ForeignKey(nameof(StudentInDep))]

        public int Dep_Id { get; set; }
        public ICollection<Stud_Course> Stud_Course {  get; set; }=new HashSet<Stud_Course>();



    }
}

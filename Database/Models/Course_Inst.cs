using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G00_EF03.Database.Models
{
    
        [PrimaryKey(nameof(Course_ID),nameof(inst_ID))]
    internal class Course_Inst
    {
        public Course Course { get; set; }
        [ForeignKey(nameof(Course))]
        public int Course_ID {  get; set; }
        public Instructor instructor { get; set; }
        [ForeignKey(nameof(instructor))]
        public int inst_ID { get; set; }
        public string evaluate {  get; set; }

    }
}

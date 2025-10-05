using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Students.EgyptianStudents
{
    public class NewEgyptianStudent : EgyptianStudent 
    {
        public string HighSchoolDivision { get; set; } = null!;
        public bool HighSchoolFromAbroad { get; set; }

        [Range(1, 650, ErrorMessage = "The high school GPA must be between 1 and 650.")]
        public double HighSchoolGPA { get; set; }

        [Range(1, 100, ErrorMessage = "The high school percentage must be between 1 and 100.")]
        public double HighSchoolPercentage { get; set; }  // Config from 1 to 100
    }
}

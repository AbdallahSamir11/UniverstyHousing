using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Students.ForeignStudents
{
    public class OldForeignStudent : ForeignStudent
    { 

        [Range(1, 100, ErrorMessage = "The Rating Percentage Must from 1 to 100 .")]
        public double RatingPercentage { get; set; }
        public string HousingInPreviousYears { get; set; } = null!;
    }
}

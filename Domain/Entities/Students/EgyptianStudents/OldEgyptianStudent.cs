using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Students.EgyptianStudents
{
    public class OldEgyptianStudent : EgyptianStudent
    {
        public double RatingPercentage { get; set; }
        public string HousingInPreviousYears { get; set; } = null!;
    }
}

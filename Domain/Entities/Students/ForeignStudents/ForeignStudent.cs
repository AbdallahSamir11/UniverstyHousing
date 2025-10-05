
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Students.ForeignStudents
{
    public abstract class ForeignStudent : Student
    {
        public string PassportIssuingAuthority { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string Nationality { get; set; } = null!;
    }
}

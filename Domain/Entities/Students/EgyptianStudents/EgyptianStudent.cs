
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Students.EgyptianStudents
{
    public abstract class EgyptianStudent : Student
    {
        public string FatherName { get; set; } = null!;
        public string FatherNationalId { get; set; } = null!;
        public string FatherJob { get; set; } = null!;


        [Phone]
        public string FatherPhone { get; set; } = null!;
        public string GuardianName { get; set; } = null!;
        public string GuardianRelationship { get; set; } = null!;
        public string GuardianNationalId { get; set; } = null!;
        [Phone]
        public string GuardianPhone { get; set; } = null!;
        public string SituationRelatedToTheParents { get; set; } = null!;
        public bool TheFamilyIsOutside { get; set; } 
        public bool PeopleWithSpecialNeeds { get; set; }

    }
}

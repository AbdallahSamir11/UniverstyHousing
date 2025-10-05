using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Students
{
    public class AcceptedStudent
    {
        public int Id { get; set; } 
        public DateTime AcceptanceDate { get; set; } = DateTime.UtcNow; 
        public string AcceptedBy { get; set; } = null!;

        public int StudentId { get; set; } 
        public Student Student { get; set; } = null!;
    }
}

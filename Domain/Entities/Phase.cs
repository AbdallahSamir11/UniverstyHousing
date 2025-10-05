using Domain.Entities.Students;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Phase
    {
        public int Id { get; set; }

        public string PhaseName { get; set; } = null!;

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public bool IsOpened { get; private set; }
        public List<Student> Students { get; set; } = new List<Student>();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.PhaseDtos
{
    public class PhaseDto
    {
        public int Id { get; set; }
        public string PhaseName { get; set; } = null!;
        public bool IsOpened { get; set; }
    }
}

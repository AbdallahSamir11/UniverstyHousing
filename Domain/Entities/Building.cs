using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Building
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public ICollection<Room> Rooms { get; set; } = new List<Room>() ;

    }
}

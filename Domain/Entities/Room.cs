using Domain.Entities.Students;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Room
    {
        public int Id { get; set; }

        [Required]
        [Range(1, int.MaxValue , ErrorMessage = "Room number must be a positive integer")]
        public int RoomNumber { get; set; }

        [Required]
        [Range(1, int.MaxValue , ErrorMessage = "Room capacity must be a positive integer")]
        public int RoomCapacity { get; set; }

        public int BuildingId { get; set; }
        public Building Building { get; set; } = null!;

        public ICollection<Student> Students { get; set; } = new List<Student>();

    }
}

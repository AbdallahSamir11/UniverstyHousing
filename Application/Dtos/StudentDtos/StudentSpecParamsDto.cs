using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.StudentDtos
{
    public class StudentSpecParamsDto
    {
        private int pagesize = 100;

        public int Pagesize
        {
            get { return pagesize; }
            set { pagesize = value > 100 ? 100 : value; }
        }

        public int PageIndex { get; set; } = 1;

        public string? Name { get; set; }

        public string? RatingOfTheLastYear { get; set; }

        public string? NationalIdOrPassportNumber { get; set; }
        public string? Type { get; set; }
        public string? PlaceOfResidence { get; set; }
        public string? College { get; set; }
        public string? AcademicYear { get; set; }

        public bool? IsAccepted { get; set; }



    }
}

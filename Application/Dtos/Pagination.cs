using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class Pagination<T>
    {

        public Pagination(int pageIndex, int pagesize, int count, IReadOnlyList<T> data)
        {
            PageIndex = pageIndex;
            PageSize = pagesize;
            Count = count;
            Data = data;
        }

        public int PageSize { get; set; }

        public int PageIndex { get; set; }

        public int Count { get; set; }

        public IReadOnlyList<T> Data { get; set; }

    }
}

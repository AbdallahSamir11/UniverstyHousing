using Domain.Entities.Students;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.IRepositories
{
    public interface IAcceptedStudentRepository : IGenericRepository<AcceptedStudent>
    {
        Task<List<int>> GetAcceptedStudentIdsAsync(List<int> studentIds);
        Task<int> GetAcceptedStudentsCountAsync();
        Task AddAcceptedStudentsAsync(List<AcceptedStudent> acceptedStudents);
    }
}

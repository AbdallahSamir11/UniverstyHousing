using Domain.Entities.Students;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.IRepositories
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        IQueryable<Student> GetStudentsWithIncludes();
        Task<Student?> GetByNationalIdAsync(string nationalId);
        Task<List<Student>> GetStudentsByNationalIdsAsync(List<string> nationalIds);
        Task<List<int>> GetAcceptedStudentIdsAsync(List<int> studentIds);
        Task AddAcceptedStudentsAsync(List<AcceptedStudent> acceptedStudents);
        Task<int> GetAcceptedStudentsCountAsync();
    }
}

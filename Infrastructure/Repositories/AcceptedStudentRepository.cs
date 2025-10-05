using Application.IRepositories;
using Domain.Entities.Students;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class AcceptedStudentRepository : GenericRepository<AcceptedStudent>, IAcceptedStudentRepository
    {
        private readonly AppIdentityDbContext _context;

        public AcceptedStudentRepository(AppIdentityDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<int>> GetAcceptedStudentIdsAsync(List<int> studentIds)
        {
            return await _context.AcceptedStudents
                .Where(a => studentIds.Contains(a.StudentId))
                .Select(a => a.StudentId)
                .ToListAsync();
        }

        public async Task<int> GetAcceptedStudentsCountAsync()
        {
            return await _context.AcceptedStudents.CountAsync();
        }

        public async Task AddAcceptedStudentsAsync(List<AcceptedStudent> acceptedStudents)
        {
            await _context.AcceptedStudents.AddRangeAsync(acceptedStudents);
            await _context.SaveChangesAsync();
        }
    }
}

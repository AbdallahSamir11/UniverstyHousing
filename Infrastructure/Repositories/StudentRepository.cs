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
    public class StudentRepository : GenericRepository<Student>, IStudentRepository
    {
        public StudentRepository(AppIdentityDbContext context) : base(context) { }

        public IQueryable<Student> GetStudentsWithIncludes() =>
            _dbSet
                .Include(s => s.User)
                .Include(s => s.Room)
                .ThenInclude(r => r.Building)
                .Include(s => s.Phase)
                .Include(s => s.AcceptedStudent)
                .AsQueryable();

        public async Task<Student?> GetByNationalIdAsync(string nationalId) =>
            await _dbSet.Include(s => s.User)
                        .FirstOrDefaultAsync(s => s.NationalIdOrPassportNumber == nationalId);

        public async Task<List<Student>> GetStudentsByNationalIdsAsync(List<string> nationalIds) =>
            await _dbSet.Include(s => s.User)
                        .Where(s => nationalIds.Contains(s.NationalIdOrPassportNumber))
                        .ToListAsync();

        public async Task<List<int>> GetAcceptedStudentIdsAsync(List<int> studentIds) =>
            await _context.Set<AcceptedStudent>()
                          .Where(a => studentIds.Contains(a.StudentId))
                          .Select(a => a.StudentId)
                          .ToListAsync();

        public async Task AddAcceptedStudentsAsync(List<AcceptedStudent> acceptedStudents)
        {
            await _context.Set<AcceptedStudent>().AddRangeAsync(acceptedStudents);
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetAcceptedStudentsCountAsync() =>
            await _context.Set<AcceptedStudent>().CountAsync();
    }
}

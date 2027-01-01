using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using ClinicManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Repositories.Classes
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(ClinicDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
            => await _set.AsNoTracking()
                .Include(d => d.Clinic)
                .OrderBy(d => d.FullName)
                .ToListAsync(ct);

        public Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
            => _set.Include(d => d.Clinic).FirstOrDefaultAsync(d => d.Id == id, ct);

        public async Task<IEnumerable<Doctor>> GetByClinicAsync(int clinicId, CancellationToken ct = default)
            => await _set.AsNoTracking()
                .Include(d => d.Clinic)
                .Where(d => d.ClinicId == clinicId)
                .OrderBy(d => d.FullName)
                .ToListAsync(ct);
    }
}
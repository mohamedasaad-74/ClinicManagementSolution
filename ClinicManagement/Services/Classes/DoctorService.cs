using AutoMapper;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Entities;

using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IMapper _mapper;

        public DoctorService(IGenericRepository<Doctor> DoctorRepository, IMapper mapper)
        {
            _doctorRepository = DoctorRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            return doctor is null ? null : _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto?> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            if (await _doctorRepository.AnyAsync(c => c.FullName == dto.FullName, ct))
                return null;

            var doctor = _mapper.Map<Doctor>(dto);
            await _doctorRepository.AddAsync(doctor, ct);
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            if (await _doctorRepository.AnyAsync(c => c.FullName == dto.FullName && c.Id != id, ct))
                return false;

            _mapper.Map(dto, doctor);

            await _doctorRepository.UpdateAsync(doctor, ct);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            await _doctorRepository.DeleteAsync(doctor, ct);
            return true;
        }
    }
}
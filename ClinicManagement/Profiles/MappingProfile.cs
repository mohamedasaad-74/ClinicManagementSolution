using AutoMapper;
using ClinicManagement.DTOs.Clincs;
using ClinicManagement.DTOs.Doctors;

using ClinicManagement.Entities;

namespace ClinicManagement.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapClinics();
           
            MapDoctors();
        }

        private void MapClinics()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
        }

      

      private void MapDoctors()
        {
            CreateMap<Doctor, DoctorDto>()
          .ForMember(dest => dest.ClinicName,
              opt => opt.MapFrom(src => src.Clinic != null ? src.Clinic.Name : null));

            CreateMap<CreateDoctorDto, Doctor>();

            CreateMap<UpdateDoctorDto, Doctor>();
        }
    }
}

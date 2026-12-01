using AutoMapper;
using Task5.DAL.Models;
using Task5.ViewModels;

namespace Task5.Helper
{
    public class PatientProfile : Profile
    {
        public PatientProfile()
        {
            CreateMap<Patient, PatientViewModel>().ReverseMap();
        }
    }
}

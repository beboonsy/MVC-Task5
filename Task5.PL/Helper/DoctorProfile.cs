using AutoMapper;
using Task5.DAL.Models;
using Task5.ViewModels;

namespace Task5.Helper
{
    public class DoctorProfile : Profile
    {
        public DoctorProfile()
        {
            CreateMap<Doctor, DoctorViewModel>().ReverseMap();
        }
    }
}

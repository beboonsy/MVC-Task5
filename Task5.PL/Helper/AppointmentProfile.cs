using AutoMapper;
using Task5.DAL.Models;
using Task5.ViewModels;

namespace Task5.Helper
{
    public class AppointmentProfile : Profile
    {
        public AppointmentProfile()
        {
            CreateMap<Appointment, AppointmentViewModel>().ReverseMap();
        }
    }
}

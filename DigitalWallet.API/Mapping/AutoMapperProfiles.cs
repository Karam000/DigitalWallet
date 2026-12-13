using AutoMapper;
using DigitalWallet.API.Models.Domain;
using DigitalWallet.API.Models.DTO;

namespace DigitalWallet.API.Mapping
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<PaytechTransactionDTO, PaytechTransactionFormat>().ReverseMap();
        }
    }
}

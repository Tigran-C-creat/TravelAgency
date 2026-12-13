using AutoMapper;
using TravelAgency.Application.Commands.Company;
using TravelAgency.Domain.Entities;

namespace TravelAgency.Application.Profiles;

public class CompanyProfile : Profile
{
    public CompanyProfile()
    {
        //CreateMap<CompanyEntity, CompanyDto>();

        CreateMap<CreateCompanyCommand, CompanyEntity>()
            .ForMember(x => x.Id, opt => opt.Ignore());
    }
}

using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Entities.Account;
using alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels;
using AutoMapper;

namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.Mappgin
{
    public class MappginProfile:Profile
    {
        public MappginProfile()
        {
            CreateMap<UsuariosSignUpViewModels, Usuarios>().ReverseMap();
            CreateMap<UsuariosSignInViewModel, Usuarios>().ReverseMap();
            CreateMap<CreateRolesViewModel,Roles>().ReverseMap();
            CreateMap<DeleteRolesViewModel,Roles>().ReverseMap();
            CreateMap<ConfirmEmailViewModel, Usuarios>().ReverseMap();
            CreateMap<ClientesSistemaViewModel, ClientesSistema>().ReverseMap();
            CreateMap<ClientesBarbeariaViewModel, ClientesBarbearia>().ReverseMap();
            CreateMap<AgendamentosViewModel, Agendamentos>().ReverseMap();
            CreateMap<ProfilesViewModel, Profiles>().ReverseMap();
            CreateMap<CadastrarAvatarViewModel, Profiles>().ReverseMap();
            //CreateMap<ProfilesViewModel, Profiles>()
            //    .ForMember(dest => dest.Avatar, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.Avatar)? Convert.FromBase64String(src.Avatar):null))
            //    .ReverseMap();
        }
    }
}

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
        }
    }
}

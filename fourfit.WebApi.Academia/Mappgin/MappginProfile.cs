using AutoMapper;
using fourfit.Domain.Entities;
using fourfit.Domain.Entities.Account;
using fourfit.WebApi.Academia.ViewModels;
using fourfit.WebApi.Academia.ViewModels.Checkin;
using fourfit.WebApi.Academia.ViewModels.Cargos;
using fourfit.WebApi.Academia.ViewModels.Empresas;
using fourfit.WebApi.Academia.ViewModels.Funcionarios;
using fourfit.WebApi.Academia.ViewModels.GradeHorarios;
using fourfit.WebApi.Academia.ViewModels.Modalidades;
using fourfit.WebApi.Academia.ViewModels.Partners;
using fourfit.WebApi.Academia.ViewModels.ReservasAula;
using fourfit.WebApi.Academia.ViewModels.TurmasAula;
using fourfit.WebApi.Academias.ViewModels;

namespace fourfit.WebApi.Academia.Mappgin
{
    public class MappginProfile : Profile
    {
        public MappginProfile()
        {
            CreateMap<UsuariosSignUpViewModels, Usuarios>().ReverseMap();
            CreateMap<UsuariosSignInViewModel, Usuarios>().ReverseMap();
            CreateMap<CreateRolesViewModel, Roles>().ReverseMap();
            CreateMap<DeleteRolesViewModel, Roles>().ReverseMap();
            CreateMap<ConfirmEmailViewModel, Usuarios>().ReverseMap();
            CreateMap<ClientesSistemaViewModel, ClientesSistema>().ReverseMap();
            CreateMap<ClientesAcademiaViewModel, ClientesAcademia>().ReverseMap();
            CreateMap<AgendamentosViewModel, Agendamentos>().ReverseMap();
            CreateMap<ProfilesViewModel, Profiles>().ReverseMap();
            CreateMap<CadastrarAvatarViewModel, Profiles>().ReverseMap();
            CreateMap<EmpresaViewModel, Empresas>().ReverseMap();
            CreateMap<EstabelecimentoViewModel, Estabelecimentos>().ReverseMap();
            CreateMap<EnderecoEstabelecimentoViewModel, EnderecoEstabelecimentos>().ReverseMap();
            CreateMap<UsuarioEstabelecimentoViewModel, UsuarioEstabelecimento>().ReverseMap();
            CreateMap<CadastroFuncionarioViewModel, Funcionarios>().ReverseMap();
            CreateMap<TipoUsuarioViewModel, TipoUsuario>().ReverseMap();
            CreateMap<FuncionarioServicosViewModel, FuncionarioServicos>().ReverseMap();
            CreateMap<CargoViewModel, Cargos>().ReverseMap();
            CreateMap<ModalidadeViewModel, Modalidades>().ReverseMap();
            CreateMap<GradeHorarioItemViewModel, GradeHorarioItem>().ReverseMap();
            CreateMap<GradeHorarioViewModel, GradeHorario>().ReverseMap();
            CreateMap<GradeHorarioDiaSemanaViewModel, GradeHorarioDiaSemana>().ReverseMap();
            CreateMap<TurmaAulaViewModel, TurmaAula>().ReverseMap();
            CreateMap<ReservaAulaViewModel, ReservaAula>().ReverseMap();
            CreateMap<CheckinViewModel, Checkin>().ReverseMap();
            CreateMap<PartnerIntegrationConfigViewModel, fourfit.Domain.Entities.Partners.PartnerIntegrationConfig>().ReverseMap();
        }
    }
}

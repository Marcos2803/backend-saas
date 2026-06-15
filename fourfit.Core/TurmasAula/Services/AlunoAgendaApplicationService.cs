using fourfit.Core.TurmasAula.Contracts;
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;

namespace fourfit.Core.TurmasAula.Services
{
    public sealed class AlunoAgendaApplicationService : IAlunoAgendaApplicationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAlunoSelfServiceContextService _alunoSelfServiceContextService;

        public AlunoAgendaApplicationService(
            IUnitOfWork unitOfWork,
            IAlunoSelfServiceContextService alunoSelfServiceContextService)
        {
            _unitOfWork = unitOfWork;
            _alunoSelfServiceContextService = alunoSelfServiceContextService;
        }

        public async Task<IReadOnlyCollection<AlunoAgendaItemDto>> ListarAsync(
            DateTime? dataAula,
            CancellationToken cancellationToken = default)
        {
            var context = await _alunoSelfServiceContextService.ResolveAsync(
                "unit.turmas.read",
                cancellationToken);

            var turmas = await _unitOfWork.TurmaAulaRepository.BuscarTodosAsync(
                estabelecimentoId: context.OperationalContext.ActiveEstabelecimentoId,
                dataAula: dataAula);

            return turmas.Select(MapAgendaItem).ToArray();
        }

        private static AlunoAgendaItemDto MapAgendaItem(TurmaAula turma)
        {
            return new AlunoAgendaItemDto
            {
                Id = turma.Id,
                EstabelecimentoId = turma.EstabelecimentoId,
                EstabelecimentoNomeFantasia = turma.Estabelecimento?.NomeFantasia ?? string.Empty,
                ModalidadeId = turma.ModalidadeId,
                ModalidadeDescricao = turma.Modalidade?.Descricao ?? string.Empty,
                FuncionarioId = turma.FuncionarioId,
                CoachNome = turma.Funcionario?.NomeFuncionario ?? string.Empty,
                Titulo = turma.Titulo ?? string.Empty,
                Descricao = turma.Descricao,
                DataAula = turma.DataAula,
                HoraInicio = turma.HoraInicio,
                HoraFim = turma.HoraFim,
                CapacidadeMaxima = turma.CapacidadeMaxima,
                PermiteListaEspera = turma.PermiteListaEspera,
                Ativa = turma.Ativa
            };
        }

    }
}

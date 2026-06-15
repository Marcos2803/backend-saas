using fourfit.Core.Partners.Contracts;
using fourfit.Domain.Entities.Partners;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;

namespace fourfit.Core.Partners.Services
{
    public sealed class PartnerClassSyncService : IPartnerClassSyncService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPartnerProviderFactory _partnerProviderFactory;

        public PartnerClassSyncService(
            IUnitOfWork unitOfWork,
            IPartnerProviderFactory partnerProviderFactory)
        {
            _unitOfWork = unitOfWork;
            _partnerProviderFactory = partnerProviderFactory;
        }

        public async Task<PartnerClassPublishResultDto> SyncTurmaAsync(long turmaAulaId, PartnerProviderType provider)
        {
            var turma = await _unitOfWork.TurmaAulaRepository.BuscarPorIdAsync(turmaAulaId);
            if (turma == null)
            {
                throw new InvalidOperationException("Turma nao encontrada para sincronizacao.");
            }

            var config =
                await _unitOfWork.PartnerIntegrationConfigRepository.BuscarAtivaPorEstabelecimentoAsync(
                    turma.EstabelecimentoId,
                    provider);

            if (config == null)
            {
                throw new InvalidOperationException(
                    "Nenhuma configuracao ativa de parceiro foi encontrada para esta unidade.");
            }

            var request = new PartnerClassPublishRequestDto
            {
                Provider = provider,
                EmpresaId = config.EmpresaId,
                EstabelecimentoId = turma.EstabelecimentoId,
                TurmaAulaId = turma.Id,
                GradeHorarioId = turma.GradeHorarioId,
                Title = turma.Titulo ?? $"Turma {turma.Id}",
                Description = turma.Descricao,
                CoachName = turma.Funcionario?.NomeFuncionario,
                ModalityName = turma.Modalidade?.Descricao,
                DataAula = turma.DataAula,
                HoraInicio = turma.HoraInicio,
                HoraFim = turma.HoraFim,
                CapacidadeMaxima = turma.CapacidadeMaxima,
                PermiteListaEspera = turma.PermiteListaEspera,
                Timezone = config.Timezone
            };

            var partnerProvider = _partnerProviderFactory.Resolve(provider);
            var mapping =
                await _unitOfWork.PartnerClassMappingRepository.BuscarPorTurmaAsync(turma.Id, provider);

            PartnerClassPublishResultDto result;
            if (!turma.Ativa)
            {
                if (mapping == null || string.IsNullOrWhiteSpace(mapping.ExternalEventId) || string.IsNullOrWhiteSpace(mapping.ExternalOccurrenceId))
                {
                    return new PartnerClassPublishResultDto
                    {
                        Provider = provider,
                        Success = true,
                        ExternalStatus = "skipped",
                        Message = "Turma inativa sem mapping externo. Nenhuma acao necessaria."
                    };
                }

                result = await partnerProvider.HideClassAsync(
                    config,
                    mapping.ExternalEventId,
                    mapping.ExternalOccurrenceId);

                mapping.AtualizarSync(
                    result.ExternalEventId,
                    result.ExternalOccurrenceId,
                    result.ExternalStatus,
                    PartnerSyncStatus.Hidden);

                await _unitOfWork.PartnerClassMappingRepository.Atualizar(mapping);
                await _unitOfWork.CommitAsync();
                return result;
            }

            if (mapping == null)
            {
                result = await partnerProvider.PublishClassAsync(config, request);
                mapping = new PartnerClassMapping
                {
                    Provider = provider,
                    TurmaAulaId = turma.Id,
                    GradeHorarioId = turma.GradeHorarioId
                };
                mapping.AtualizarSync(
                    result.ExternalEventId,
                    result.ExternalOccurrenceId,
                    result.ExternalStatus,
                    result.Success ? PartnerSyncStatus.Synced : PartnerSyncStatus.Failed);

                await _unitOfWork.PartnerClassMappingRepository.Cadastrar(mapping);
            }
            else
            {
                result = await partnerProvider.UpdateClassAsync(
                    config,
                    request,
                    mapping.ExternalEventId ?? string.Empty,
                    mapping.ExternalOccurrenceId);

                mapping.AtualizarSync(
                    result.ExternalEventId,
                    result.ExternalOccurrenceId,
                    result.ExternalStatus,
                    result.Success ? PartnerSyncStatus.Synced : PartnerSyncStatus.Failed);

                await _unitOfWork.PartnerClassMappingRepository.Atualizar(mapping);
                await _unitOfWork.CommitAsync();
            }

            return result;
        }

        public async Task<IReadOnlyCollection<PartnerClassPublishResultDto>> SyncGradeAsync(long gradeHorarioId, PartnerProviderType provider)
        {
            var turmas = await _unitOfWork.TurmaAulaRepository.BuscarTodosAsync();
            var turmasDaGrade = turmas
                .Where(x => x.GradeHorarioId == gradeHorarioId)
                .Select(x => x.Id)
                .ToList();

            var results = new List<PartnerClassPublishResultDto>(turmasDaGrade.Count);
            foreach (var turmaId in turmasDaGrade)
            {
                var result = await SyncTurmaAsync(turmaId, provider);
                results.Add(result);
            }

            return results;
        }
    }
}

using fourfit.Core.Financeiro.Contracts;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;
using fourfit.Domain.Entities.Financeiro;

namespace fourfit.Core.Financeiro.Services
{
    public class FinanceiroContaReceberService : IFinanceiroContaReceberService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFinanceiroContratoSincronizacaoService _financeiroContratoSincronizacaoService;

        public FinanceiroContaReceberService(
            IUnitOfWork unitOfWork,
            IFinanceiroContratoSincronizacaoService financeiroContratoSincronizacaoService)
        {
            _unitOfWork = unitOfWork;
            _financeiroContratoSincronizacaoService = financeiroContratoSincronizacaoService;
        }

        public Task<ContaReceber> GerarAdesaoAsync(GerarContaReceberAdesaoCommand command)
        {
            return GerarAdesaoInternalAsync(command);
        }

        public async Task CancelarAsync(long contaReceberId, string? observacao)
        {
            var conta = await _unitOfWork.ContaReceberRepository.BuscarPorIdAsync(contaReceberId)
                ?? throw new InvalidOperationException("Conta a receber nao encontrada.");

            conta.StatusContaReceber = StatusContaReceberEnum.Cancelada;
            conta.DataCancelamento = DateTime.Now;
            conta.Observacao = observacao;
            conta.AtualizadoEm = DateTime.Now;

            await _unitOfWork.BaseRepository<ContaReceber>().Atualizar(conta);
            await _financeiroContratoSincronizacaoService.CancelarMensalidadePorContaReceberAsync(conta.Id, observacao);
            await _unitOfWork.CommitAsync();
        }

        private async Task<ContaReceber> GerarAdesaoInternalAsync(GerarContaReceberAdesaoCommand command)
        {
            var valorBruto = command.ValorPlano + command.ValorMatricula;
            var valorLiquido = Math.Max(0, valorBruto - command.ValorDesconto);

            var conta = new ContaReceber
            {
                EmpresaId = command.EmpresaId,
                EstabelecimentoId = command.EstabelecimentoId,
                ClienteAcademiaId = command.ClienteAcademiaId,
                PlanoAlunoId = command.PlanoAlunoId,
                Descricao = "Adesao de plano",
                OrigemReceita = command.OrigemReceita,
                CategoriaReceita = CategoriaReceitaEnum.Plano,
                StatusContaReceber = StatusContaReceberEnum.Aberta,
                ValorPlano = command.ValorPlano,
                ValorMatricula = command.ValorMatricula,
                ValorBruto = valorBruto,
                ValorDesconto = command.ValorDesconto,
                ValorJuros = 0,
                ValorMulta = 0,
                ValorTaxaParceiro = 0,
                ValorLiquido = valorLiquido,
                ValorAberto = valorLiquido,
                DataCompetencia = command.DataCompetencia,
                DataVencimento = command.DataVencimento,
                DataEmissao = DateTime.Now,
                Observacao = command.Observacao,
                CriadoEm = DateTime.Now
            };

            var id = await _unitOfWork.BaseRepository<ContaReceber>().CadastrarComRetorno(conta);
            conta.Id = id;
            await _financeiroContratoSincronizacaoService.SincronizarContaReceberAdesaoAsync(command, conta);
            return conta;
        }
    }
}

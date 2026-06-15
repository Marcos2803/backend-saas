using fourfit.Core.Financeiro.Contracts;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;
using fourfit.Domain.Entities.Financeiro;

namespace fourfit.Core.Financeiro.Services
{
    public class FinanceiroRecebimentoService : IFinanceiroRecebimentoService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFinanceiroContratoSincronizacaoService _financeiroContratoSincronizacaoService;

        public FinanceiroRecebimentoService(
            IUnitOfWork unitOfWork,
            IFinanceiroContratoSincronizacaoService financeiroContratoSincronizacaoService)
        {
            _unitOfWork = unitOfWork;
            _financeiroContratoSincronizacaoService = financeiroContratoSincronizacaoService;
        }

        public async Task<Recebimento> RegistrarAsync(RegistrarRecebimentoCommand command)
        {
            return await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var conta = await _unitOfWork.ContaReceberRepository.BuscarPorIdAsync(command.ContaReceberId)
                    ?? throw new InvalidOperationException("Conta a receber nao encontrada.");

                if (conta.StatusContaReceber == StatusContaReceberEnum.Recebida)
                    throw new InvalidOperationException("A conta ja foi totalmente recebida.");

                if (conta.StatusContaReceber == StatusContaReceberEnum.Cancelada || conta.StatusContaReceber == StatusContaReceberEnum.Estornada)
                    throw new InvalidOperationException("Nao e possivel baixar uma conta cancelada ou estornada.");

                if (command.ValorRecebido <= 0)
                    throw new InvalidOperationException("O valor recebido deve ser maior que zero.");

                var valorLiquidoRecebido = command.ValorRecebido
                    - command.ValorDescontoAplicado
                    + command.ValorJurosAplicado
                    + command.ValorMultaAplicada;

                if (valorLiquidoRecebido <= 0)
                    throw new InvalidOperationException("O valor liquido do recebimento deve ser maior que zero.");

                if (valorLiquidoRecebido > conta.ValorAberto)
                    throw new InvalidOperationException("O valor do recebimento nao pode ultrapassar o saldo aberto da conta.");

                var recebimento = new Recebimento
                {
                    ContaReceberId = conta.Id,
                    MetodoPagamento = command.MetodoPagamento,
                    ValorRecebido = command.ValorRecebido,
                    ValorDescontoAplicado = command.ValorDescontoAplicado,
                    ValorJurosAplicado = command.ValorJurosAplicado,
                    ValorMultaAplicada = command.ValorMultaAplicada,
                    ValorLiquidoRecebido = valorLiquidoRecebido,
                    DataRecebimento = command.DataRecebimento,
                    ComprovanteReferencia = command.ComprovanteReferencia,
                    Observacao = command.Observacao,
                    CriadoEm = DateTime.Now
                };

                var recebimentoId = await _unitOfWork.BaseRepository<Recebimento>().CadastrarComRetorno(recebimento);
                recebimento.Id = recebimentoId;

                conta.ValorDesconto += command.ValorDescontoAplicado;
                conta.ValorJuros += command.ValorJurosAplicado;
                conta.ValorMulta += command.ValorMultaAplicada;
                conta.ValorAberto = Math.Max(0, conta.ValorAberto - valorLiquidoRecebido);
                conta.DataBaixa = conta.ValorAberto <= 0 ? command.DataRecebimento : null;
                conta.StatusContaReceber = conta.ValorAberto <= 0
                    ? StatusContaReceberEnum.Recebida
                    : StatusContaReceberEnum.Parcial;
                conta.AtualizadoEm = DateTime.Now;

                await _unitOfWork.BaseRepository<ContaReceber>().Atualizar(conta);

                var movimento = new MovimentoCaixa
                {
                    EmpresaId = conta.EmpresaId,
                    EstabelecimentoId = conta.EstabelecimentoId,
                    TipoMovimento = TipoMovimentoCaixaEnum.Entrada,
                    CategoriaFinanceira = conta.OrigemReceita == OrigemReceitaEnum.Interna
                        ? CategoriaFinanceiraEnum.ReceitaPlano
                        : CategoriaFinanceiraEnum.ReceitaParceiro,
                    OrigemMovimento = conta.OrigemReceita,
                    ContaReceberId = conta.Id,
                    RecebimentoId = recebimento.Id,
                    Descricao = conta.Descricao,
                    Valor = valorLiquidoRecebido,
                    DataMovimento = command.DataRecebimento,
                    Competencia = conta.DataCompetencia,
                    Observacao = command.Observacao,
                    CriadoEm = DateTime.Now
                };

                await _unitOfWork.BaseRepository<MovimentoCaixa>().Cadastrar(movimento);
                await _financeiroContratoSincronizacaoService.SincronizarRecebimentoAsync(conta, recebimento);

                return recebimento;
            });
        }
    }
}

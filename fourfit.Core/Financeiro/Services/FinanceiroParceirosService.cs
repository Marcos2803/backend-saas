using fourfit.Core.Financeiro.Contracts;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;
using fourfit.Domain.Entities.Financeiro;

namespace fourfit.Core.Financeiro.Services
{
    public class FinanceiroParceirosService : IFinanceiroParceirosService
    {
        private readonly IUnitOfWork _unitOfWork;

        public FinanceiroParceirosService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ContaReceber> RegistrarReceitaAsync(RegistrarReceitaParceiroCommand command)
        {
            var conta = new ContaReceber
            {
                EmpresaId = command.EmpresaId,
                EstabelecimentoId = command.EstabelecimentoId,
                ClienteAcademiaId = command.ClienteAcademiaId,
                Descricao = "Receita de parceiro",
                OrigemReceita = command.OrigemReceita,
                CategoriaReceita = CategoriaReceitaEnum.Parceiro,
                StatusContaReceber = StatusContaReceberEnum.Recebida,
                ValorPlano = 0,
                ValorMatricula = 0,
                ValorBruto = command.ValorBruto,
                ValorDesconto = 0,
                ValorJuros = 0,
                ValorMulta = 0,
                ValorTaxaParceiro = command.ValorTaxaParceiro,
                ValorLiquido = command.ValorLiquido,
                ValorAberto = 0,
                DataCompetencia = command.DataCompetencia,
                DataVencimento = command.DataCompetencia,
                DataEmissao = DateTime.Now,
                DataBaixa = DateTime.Now,
                ReferenciaExterna = command.ReferenciaExterna,
                Observacao = command.Observacao,
                CriadoEm = DateTime.Now
            };

            var id = await _unitOfWork.BaseRepository<ContaReceber>().CadastrarComRetorno(conta);
            conta.Id = id;

            var movimento = new MovimentoCaixa
            {
                EmpresaId = command.EmpresaId,
                EstabelecimentoId = command.EstabelecimentoId,
                TipoMovimento = TipoMovimentoCaixaEnum.Entrada,
                CategoriaFinanceira = CategoriaFinanceiraEnum.ReceitaParceiro,
                OrigemMovimento = command.OrigemReceita,
                ContaReceberId = conta.Id,
                Descricao = conta.Descricao,
                Valor = command.ValorLiquido,
                DataMovimento = command.DataCompetencia,
                Competencia = command.DataCompetencia,
                Observacao = command.Observacao,
                CriadoEm = DateTime.Now
            };

            await _unitOfWork.BaseRepository<MovimentoCaixa>().Cadastrar(movimento);
            return conta;
        }
    }
}

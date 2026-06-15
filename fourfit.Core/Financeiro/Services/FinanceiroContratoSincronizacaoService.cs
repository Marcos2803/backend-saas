using fourfit.Core.Financeiro.Contracts;
using fourfit.Domain.Entities.Contratos;
using fourfit.Domain.Entities.Financeiro;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;

namespace fourfit.Core.Financeiro.Services
{
    public class FinanceiroContratoSincronizacaoService : IFinanceiroContratoSincronizacaoService
    {
        private readonly IUnitOfWork _unitOfWork;

        public FinanceiroContratoSincronizacaoService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<MensalidadeContrato?> SincronizarContaReceberAdesaoAsync(
            GerarContaReceberAdesaoCommand command,
            ContaReceber contaReceber)
        {
            if (!command.ContratoAlunoId.HasValue)
            {
                return null;
            }

            var contrato = await _unitOfWork.ContratoAlunoRepository.BuscarPorIdAsync(command.ContratoAlunoId.Value)
                ?? throw new InvalidOperationException("Contrato do aluno nao encontrado para sincronizacao financeira.");

            // Sprint 2 cobre apenas a competencia inicial de adesao.
            var mensalidade = await _unitOfWork.MensalidadeContratoRepository.BuscarPorContratoESequenciaAsync(
                contrato.Id,
                sequenciaCompetencia: 1);

            if (mensalidade == null)
            {
                mensalidade = new MensalidadeContrato
                {
                    CriadoEm = DateTime.Now
                };

                mensalidade.AtualizarDados(
                    contrato.Id,
                    contrato.EmpresaId,
                    contrato.EstabelecimentoId,
                    contrato.ClienteAcademiaId,
                    sequenciaCompetencia: 1,
                    command.ValorPlano,
                    command.ValorMatricula,
                    command.ValorDesconto,
                    command.DataCompetencia,
                    command.DataVencimento,
                    contaReceber.DataEmissao,
                    command.Observacao);

                var mensalidadeId = await _unitOfWork.BaseRepository<MensalidadeContrato>().CadastrarComRetorno(mensalidade);
                mensalidade.Id = mensalidadeId;
            }

            AplicarSnapshotContaReceber(mensalidade, contaReceber, valorDescontoBaseFallback: command.ValorDesconto);
            mensalidade.VincularContaReceber(contaReceber.Id, contaReceber.ReferenciaExterna);
            await _unitOfWork.BaseRepository<MensalidadeContrato>().Atualizar(mensalidade);
            await _unitOfWork.CommitAsync();

            return mensalidade;
        }

        public async Task<PagamentoMensalidade?> SincronizarRecebimentoAsync(
            ContaReceber contaReceber,
            Recebimento recebimento)
        {
            var mensalidade = await ResolveMensalidadePorContaReceberAsync(contaReceber);
            if (mensalidade == null)
            {
                return null;
            }

            var existente = await _unitOfWork.PagamentoMensalidadeRepository.BuscarPorRecebimentoIdAsync(recebimento.Id);
            if (existente != null)
            {
                await RecalcularMensalidadeAsync(mensalidade.Id);
                return existente;
            }

            var pagamento = new PagamentoMensalidade
            {
                CriadoEm = DateTime.Now
            };

            pagamento.AtualizarDados(
                mensalidade.Id,
                recebimento.MetodoPagamento,
                recebimento.ValorRecebido,
                recebimento.ValorDescontoAplicado,
                recebimento.ValorJurosAplicado,
                recebimento.ValorMultaAplicada,
                recebimento.DataRecebimento,
                recebimento.Id,
                recebimento.ComprovanteReferencia,
                recebimento.Observacao);

            var pagamentoId = await _unitOfWork.BaseRepository<PagamentoMensalidade>().CadastrarComRetorno(pagamento);
            pagamento.Id = pagamentoId;

            await RecalcularMensalidadeAsync(mensalidade.Id);
            return pagamento;
        }

        public async Task CancelarMensalidadePorContaReceberAsync(long contaReceberId, string? observacao)
        {
            var contaReceber = await _unitOfWork.ContaReceberRepository.BuscarPorIdAsync(contaReceberId);
            var mensalidade = contaReceber != null
                ? await ResolveMensalidadePorContaReceberAsync(contaReceber)
                : await _unitOfWork.MensalidadeContratoRepository.BuscarPorContaReceberIdAsync(contaReceberId);

            if (mensalidade == null)
            {
                return;
            }

            if (contaReceber != null)
            {
                AplicarSnapshotContaReceber(mensalidade, contaReceber, mensalidade.ValorDescontoBase);
            }

            mensalidade.Observacao = observacao ?? mensalidade.Observacao;
            mensalidade.AtualizarStatus(StatusMensalidadeContratoEnum.Cancelada);
            await _unitOfWork.BaseRepository<MensalidadeContrato>().Atualizar(mensalidade);
            await _unitOfWork.CommitAsync();
        }

        private async Task RecalcularMensalidadeAsync(long mensalidadeContratoId)
        {
            var mensalidade = await _unitOfWork.MensalidadeContratoRepository.BuscarPorIdAsync(mensalidadeContratoId)
                ?? throw new InvalidOperationException("Mensalidade do contrato nao encontrada para recalculo.");

            var pagamentos = await _unitOfWork.PagamentoMensalidadeRepository.BuscarPorMensalidadeAsync(mensalidadeContratoId);
            mensalidade.RecalcularSaldos(pagamentos);
            await _unitOfWork.BaseRepository<MensalidadeContrato>().Atualizar(mensalidade);
            await _unitOfWork.CommitAsync();
        }

        private async Task<MensalidadeContrato?> ResolveMensalidadePorContaReceberAsync(ContaReceber contaReceber)
        {
            var mensalidade = await _unitOfWork.MensalidadeContratoRepository.BuscarPorContaReceberIdAsync(contaReceber.Id);
            if (mensalidade != null)
            {
                return mensalidade;
            }

            if (!contaReceber.PlanoAlunoId.HasValue)
            {
                return null;
            }

            var contrato = await _unitOfWork.ContratoAlunoRepository.BuscarPorPlanoAlunoIdAsync(contaReceber.PlanoAlunoId.Value);
            if (contrato == null)
            {
                return null;
            }

            mensalidade = await _unitOfWork.MensalidadeContratoRepository.BuscarPorContratoESequenciaAsync(
                contrato.Id,
                sequenciaCompetencia: 1);

            if (mensalidade == null)
            {
                return null;
            }

            AplicarSnapshotContaReceber(mensalidade, contaReceber, mensalidade.ValorDescontoBase);
            mensalidade.VincularContaReceber(contaReceber.Id, contaReceber.ReferenciaExterna);
            await _unitOfWork.BaseRepository<MensalidadeContrato>().Atualizar(mensalidade);
            await _unitOfWork.CommitAsync();

            return mensalidade;
        }

        private static void AplicarSnapshotContaReceber(
            MensalidadeContrato mensalidade,
            ContaReceber contaReceber,
            decimal valorDescontoBaseFallback)
        {
            mensalidade.EmpresaId = Convert.ToInt32(contaReceber.EmpresaId);
            mensalidade.EstabelecimentoId = Convert.ToInt32(contaReceber.EstabelecimentoId);
            mensalidade.ClienteAcademiaId = contaReceber.ClienteAcademiaId ?? mensalidade.ClienteAcademiaId;
            mensalidade.ValorPlano = contaReceber.ValorPlano;
            mensalidade.ValorMatricula = contaReceber.ValorMatricula;
            mensalidade.ValorBruto = contaReceber.ValorBruto;
            mensalidade.ValorDescontoBase = mensalidade.ValorDescontoBase > 0
                ? mensalidade.ValorDescontoBase
                : valorDescontoBaseFallback;
            mensalidade.ValorDesconto = contaReceber.ValorDesconto;
            mensalidade.ValorJuros = contaReceber.ValorJuros;
            mensalidade.ValorMulta = contaReceber.ValorMulta;
            mensalidade.ValorLiquido = contaReceber.ValorLiquido;
            mensalidade.ValorAberto = contaReceber.ValorAberto;
            mensalidade.DataCompetencia = contaReceber.DataCompetencia;
            mensalidade.DataVencimento = contaReceber.DataVencimento;
            mensalidade.DataEmissao = contaReceber.DataEmissao;
            mensalidade.DataCancelamento = contaReceber.DataCancelamento;
            mensalidade.StatusMensalidade = MapearStatusContaReceber(contaReceber.StatusContaReceber);
            mensalidade.AtualizadoEm = DateTime.Now;
        }

        private static StatusMensalidadeContratoEnum MapearStatusContaReceber(StatusContaReceberEnum statusContaReceber)
        {
            return statusContaReceber switch
            {
                StatusContaReceberEnum.Recebida => StatusMensalidadeContratoEnum.Recebida,
                StatusContaReceberEnum.Parcial => StatusMensalidadeContratoEnum.Parcial,
                StatusContaReceberEnum.Cancelada => StatusMensalidadeContratoEnum.Cancelada,
                StatusContaReceberEnum.Estornada => StatusMensalidadeContratoEnum.Estornada,
                _ => StatusMensalidadeContratoEnum.Aberta
            };
        }
    }
}

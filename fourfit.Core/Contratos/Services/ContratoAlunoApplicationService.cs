using fourfit.Core.Contratos.Contracts;
using fourfit.Core.LegacyCompatibility;
using fourfit.Domain.Entities;
using fourfit.Domain.Entities.Contratos;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;
using Microsoft.Extensions.Options;

namespace fourfit.Core.Contratos.Services
{
    public class ContratoAlunoApplicationService : IContratoAlunoApplicationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IOptionsMonitor<LegacyCompatibilityOptions> _legacyCompatibilityOptions;
        private readonly ILegacyCompatibilityInstrumentation _legacyCompatibilityInstrumentation;

        public ContratoAlunoApplicationService(
            IUnitOfWork unitOfWork,
            IOptionsMonitor<LegacyCompatibilityOptions> legacyCompatibilityOptions,
            ILegacyCompatibilityInstrumentation legacyCompatibilityInstrumentation)
        {
            _unitOfWork = unitOfWork;
            _legacyCompatibilityOptions = legacyCompatibilityOptions;
            _legacyCompatibilityInstrumentation = legacyCompatibilityInstrumentation;
        }

        public async Task<ContratoAlunoCompatibilidadeResult> CriarContratoAsync(CriarContratoAlunoCompatibilidadeCommand command)
        {
            var cliente = await _unitOfWork.ClientesAcademiaRepository.BuscarPorIdAsync(command.ClienteAcademiaId)
                ?? throw new InvalidOperationException("Cliente da academia nao encontrado.");
            var plano = await _unitOfWork.PlanosAcademiaRepository.BuscarPorIdAsync(command.PlanoId)
                ?? throw new InvalidOperationException("Plano nao encontrado.");

            await CancelarAtivosLegadosECanonicosAsync(
                command.ClienteAcademiaId,
                command.EmpresaId,
                command.EstabelecimentoId,
                "Plano encerrado automaticamente pela vinculacao de um novo contrato.",
                command.Origem,
                command.UsuarioResponsavelId);

            var dataFimVigencia = command.DataInicio.Date.AddMonths(command.DuracaoMeses);
            var statusContrato = MapearStatusContrato(command.StatusPlanoCompatibilidade);

            var contrato = new ContratoAluno
            {
                CriadoEm = DateTime.Now
            };

            contrato.AtualizarDados(
                command.ClienteAcademiaId,
                command.EmpresaId,
                command.EstabelecimentoId,
                command.PlanoId,
                command.ValorPlano,
                command.ValorMatricula,
                command.Desconto,
                command.DataInicio.Date,
                dataFimVigencia,
                statusContrato,
                command.TipoCobranca,
                command.DuracaoMeses);

            var contratoId = await _unitOfWork.BaseRepository<ContratoAluno>().CadastrarComRetorno(contrato);
            contrato.Id = contratoId;

            await RegistrarHistoricoContratoAsync(
                contrato.Id,
                TipoEventoContratoEnum.Criado,
                command.Observacao ?? "Contrato criado.",
                command.Origem,
                command.UsuarioResponsavelId);

            if (statusContrato == StatusContratoEnum.Ativo)
            {
                await RegistrarHistoricoContratoAsync(
                    contrato.Id,
                    TipoEventoContratoEnum.Ativado,
                    "Contrato ativado.",
                    command.Origem,
                    command.UsuarioResponsavelId);
            }

            var planoAluno = await CriarOuAtualizarPlanoAlunoCompatibilidadeAsync(
                contrato,
                plano,
                null,
                command.Observacao,
                command.StatusPlanoCompatibilidade);

            await RegistrarHistoricoPlanoAlunoAsync(
                planoAluno.Id,
                "Criado",
                command.Observacao ?? "Plano vinculado ao aluno.");

            await _unitOfWork.CommitAsync();

            return new ContratoAlunoCompatibilidadeResult
            {
                ContratoAlunoId = contrato.Id,
                PlanoAlunoId = planoAluno.Id,
                StatusContrato = contrato.StatusContrato,
                StatusPlanoCompatibilidade = command.StatusPlanoCompatibilidade
            };
        }

        public async Task AtualizarStatusViaPlanoAlunoAsync(long planoAlunoId, AtualizarStatusContratoCompatibilidadeCommand command)
        {
            var planoAluno = await _unitOfWork.PlanoAlunoRepository.BuscarPorIdAsync(planoAlunoId)
                ?? throw new InvalidOperationException("Plano do aluno nao encontrado.");

            var contrato = await EnsureContratoPorPlanoAlunoAsync(
                planoAluno,
                command.Origem,
                command.UsuarioResponsavelId);

            if (command.Congelado.HasValue)
            {
                if (command.Congelado.Value)
                {
                    await CongelarContratoAsync(
                        contrato,
                        command.MotivoCongelamento,
                        command.ObservacaoCongelamento ?? command.Observacao,
                        command.DataFimCongelamento,
                        command.Origem,
                        command.UsuarioResponsavelId);
                }
                else
                {
                    await DescongelarContratoAsync(
                        contrato,
                        command.ObservacaoCongelamento ?? command.Observacao,
                        command.Origem,
                        command.UsuarioResponsavelId);
                }
            }

            if (command.StatusPlanoCompatibilidade.HasValue)
            {
                await AtualizarStatusCanonicoAsync(
                    contrato,
                    command.StatusPlanoCompatibilidade.Value,
                    command.Observacao,
                    command.Origem,
                    command.UsuarioResponsavelId);
            }

            await CriarOuAtualizarPlanoAlunoCompatibilidadeAsync(
                contrato,
                planoAluno.PlanosAcademia,
                planoAluno,
                command.Observacao,
                command.StatusPlanoCompatibilidade);

            await _unitOfWork.CommitAsync();
        }

        public async Task<ContratoAluno?> ObterContratoVigenteAsync(long clienteAcademiaId, int empresaId, int estabelecimentoId)
        {
            var contrato = await _unitOfWork.ContratoAlunoRepository.BuscarContratoVigenteAsync(
                clienteAcademiaId,
                empresaId,
                estabelecimentoId);

            if (contrato != null)
            {
                return contrato;
            }

            var planoAtual = await _unitOfWork.PlanoAlunoRepository.BuscarPlanoAtualPorClienteAsync(clienteAcademiaId);
            if (planoAtual == null ||
                planoAtual.AlunoAcademia == null ||
                planoAtual.AlunoAcademia.EmpresaId != empresaId ||
                planoAtual.AlunoAcademia.EstabelecimentoId != estabelecimentoId)
            {
                return null;
            }

            return await EnsureContratoPorPlanoAlunoAsync(planoAtual, "ContratoAlunoApplicationService", null);
        }

        private async Task CancelarAtivosLegadosECanonicosAsync(
            long clienteAcademiaId,
            int empresaId,
            int estabelecimentoId,
            string observacao,
            string origem,
            string? usuarioResponsavelId)
        {
            var processados = new HashSet<long>();

            var contratosAtivos = await _unitOfWork.ContratoAlunoRepository.BuscarAtivosNoContextoAsync(
                clienteAcademiaId,
                empresaId,
                estabelecimentoId);

            foreach (var contrato in contratosAtivos)
            {
                processados.Add(contrato.Id);
                await CancelarContratoAsync(contrato, observacao, origem, usuarioResponsavelId);
            }

            var planosAtivos = await _unitOfWork.PlanoAlunoRepository.BuscarPlanosAtivosPorClienteAsync(clienteAcademiaId);
            foreach (var planoAtivo in planosAtivos)
            {
                var contrato = await _unitOfWork.ContratoAlunoRepository.BuscarPorPlanoAlunoIdAsync(planoAtivo.Id)
                    ?? await EnsureContratoPorPlanoAlunoAsync(planoAtivo, origem, usuarioResponsavelId);

                if (!processados.Add(contrato.Id))
                {
                    continue;
                }

                await CancelarContratoAsync(contrato, observacao, origem, usuarioResponsavelId);
            }
        }

        private async Task CancelarContratoAsync(
            ContratoAluno contrato,
            string observacao,
            string origem,
            string? usuarioResponsavelId)
        {
            contrato.AtualizarStatus(StatusContratoEnum.Cancelado);
            await _unitOfWork.BaseRepository<ContratoAluno>().Atualizar(contrato);

            var congelamentoAtivo = await _unitOfWork.CongelamentoContratoRepository.BuscarAtivoAsync(contrato.Id);
            if (congelamentoAtivo != null)
            {
                congelamentoAtivo.Encerrar(DateTime.Now, "Congelamento encerrado automaticamente pelo cancelamento do contrato.");
                await _unitOfWork.BaseRepository<CongelamentoContrato>().Atualizar(congelamentoAtivo);
                await RegistrarHistoricoContratoAsync(
                    contrato.Id,
                    TipoEventoContratoEnum.Descongelado,
                    "Congelamento encerrado automaticamente pelo cancelamento do contrato.",
                    origem,
                    usuarioResponsavelId);
            }

            await RegistrarHistoricoContratoAsync(
                contrato.Id,
                TipoEventoContratoEnum.Cancelado,
                observacao,
                origem,
                usuarioResponsavelId);

            if (contrato.PlanoAlunoId.HasValue)
            {
                var planoAluno = await _unitOfWork.PlanoAlunoRepository.BuscarPorIdAsync(contrato.PlanoAlunoId.Value);
                if (planoAluno != null)
                {
                    await CriarOuAtualizarPlanoAlunoCompatibilidadeAsync(
                        contrato,
                        planoAluno.PlanosAcademia,
                        planoAluno,
                        observacao,
                        StatusPlanoEnum.Cancelado);
                    await RegistrarHistoricoPlanoAlunoAsync(planoAluno.Id, "Cancelado", observacao);
                }
            }
        }

        private async Task AtualizarStatusCanonicoAsync(
            ContratoAluno contrato,
            StatusPlanoEnum statusPlanoCompatibilidade,
            string? observacao,
            string origem,
            string? usuarioResponsavelId)
        {
            var statusContrato = MapearStatusContrato(statusPlanoCompatibilidade);
            contrato.AtualizarStatus(statusContrato);
            await _unitOfWork.BaseRepository<ContratoAluno>().Atualizar(contrato);

            if (statusContrato == StatusContratoEnum.Cancelado)
            {
                var congelamentoAtivo = await _unitOfWork.CongelamentoContratoRepository.BuscarAtivoAsync(contrato.Id);
                if (congelamentoAtivo != null)
                {
                    congelamentoAtivo.Encerrar(DateTime.Now, "Congelamento encerrado automaticamente pelo cancelamento do contrato.");
                    await _unitOfWork.BaseRepository<CongelamentoContrato>().Atualizar(congelamentoAtivo);
                    await RegistrarHistoricoContratoAsync(
                        contrato.Id,
                        TipoEventoContratoEnum.Descongelado,
                        "Congelamento encerrado automaticamente pelo cancelamento do contrato.",
                        origem,
                        usuarioResponsavelId);
                }

                await RegistrarHistoricoContratoAsync(
                    contrato.Id,
                    TipoEventoContratoEnum.Cancelado,
                    observacao ?? "Contrato cancelado.",
                    origem,
                    usuarioResponsavelId);

                if (contrato.PlanoAlunoId.HasValue)
                {
                    await RegistrarHistoricoPlanoAlunoAsync(
                        contrato.PlanoAlunoId.Value,
                        "Cancelado",
                        observacao ?? "Status do plano atualizado.");
                }

                return;
            }

            if (statusContrato == StatusContratoEnum.Ativo)
            {
                await RegistrarHistoricoContratoAsync(
                    contrato.Id,
                    TipoEventoContratoEnum.Ativado,
                    observacao ?? "Contrato ativado.",
                    origem,
                    usuarioResponsavelId);

                if (contrato.PlanoAlunoId.HasValue)
                {
                    await RegistrarHistoricoPlanoAlunoAsync(
                        contrato.PlanoAlunoId.Value,
                        "Ativado",
                        observacao ?? "Status do plano atualizado.");
                }

                return;
            }

            if (statusContrato == StatusContratoEnum.Vencido)
            {
                await RegistrarHistoricoContratoAsync(
                    contrato.Id,
                    TipoEventoContratoEnum.Vencido,
                    observacao ?? "Contrato vencido.",
                    origem,
                    usuarioResponsavelId);

                if (contrato.PlanoAlunoId.HasValue)
                {
                    await RegistrarHistoricoPlanoAlunoAsync(
                        contrato.PlanoAlunoId.Value,
                        "Expirado",
                        observacao ?? "Status do plano atualizado.");
                }
            }
        }

        private async Task CongelarContratoAsync(
            ContratoAluno contrato,
            string? motivo,
            string? observacao,
            DateTime? dataFimCongelamento,
            string origem,
            string? usuarioResponsavelId)
        {
            if (contrato.StatusContrato != StatusContratoEnum.Ativo)
            {
                throw new InvalidOperationException("Apenas contratos ativos podem ser congelados.");
            }

            var congelamentoAtivo = await _unitOfWork.CongelamentoContratoRepository.BuscarAtivoAsync(contrato.Id);
            if (congelamentoAtivo != null)
            {
                throw new InvalidOperationException("O contrato ja possui um congelamento ativo.");
            }

            var congelamento = new CongelamentoContrato
            {
                ContratoAlunoId = contrato.Id,
                DataInicioCongelamento = DateTime.Now,
                DataFimCongelamento = dataFimCongelamento,
                Motivo = string.IsNullOrWhiteSpace(motivo) ? "Nao informado" : motivo.Trim(),
                Observacao = observacao,
                CriadoEm = DateTime.Now
            };

            await _unitOfWork.BaseRepository<CongelamentoContrato>().Cadastrar(congelamento);
            await RegistrarHistoricoContratoAsync(
                contrato.Id,
                TipoEventoContratoEnum.Congelado,
                observacao ?? "Contrato congelado.",
                origem,
                usuarioResponsavelId);

            if (contrato.PlanoAlunoId.HasValue)
            {
                await RegistrarHistoricoPlanoAlunoAsync(
                    contrato.PlanoAlunoId.Value,
                    "Congelado",
                    observacao ?? "Contrato congelado.");
            }
        }

        private async Task DescongelarContratoAsync(
            ContratoAluno contrato,
            string? observacao,
            string origem,
            string? usuarioResponsavelId)
        {
            var congelamentoAtivo = await _unitOfWork.CongelamentoContratoRepository.BuscarAtivoAsync(contrato.Id);
            if (congelamentoAtivo == null)
            {
                return;
            }

            congelamentoAtivo.Encerrar(DateTime.Now, observacao);
            await _unitOfWork.BaseRepository<CongelamentoContrato>().Atualizar(congelamentoAtivo);
            await RegistrarHistoricoContratoAsync(
                contrato.Id,
                TipoEventoContratoEnum.Descongelado,
                observacao ?? "Contrato descongelado.",
                origem,
                usuarioResponsavelId);

            if (contrato.PlanoAlunoId.HasValue)
            {
                await RegistrarHistoricoPlanoAlunoAsync(
                    contrato.PlanoAlunoId.Value,
                    "Descongelado",
                    observacao ?? "Contrato descongelado.");
            }
        }

        private async Task<ContratoAluno> EnsureContratoPorPlanoAlunoAsync(
            PlanoAluno planoAluno,
            string origem,
            string? usuarioResponsavelId)
        {
            var existente = await _unitOfWork.ContratoAlunoRepository.BuscarPorPlanoAlunoIdAsync(planoAluno.Id);
            if (existente != null)
            {
                return existente;
            }

            var cliente = planoAluno.AlunoAcademia
                ?? throw new InvalidOperationException("Nao foi possivel resolver o aluno do plano legado.");

            var contrato = new ContratoAluno
            {
                CriadoEm = planoAluno.DataCriacao
            };

            contrato.AtualizarDados(
                planoAluno.AlunoAcademiaId,
                cliente.EmpresaId,
                cliente.EstabelecimentoId,
                planoAluno.PlanoId,
                planoAluno.ValorPlano,
                planoAluno.ValorMatricula,
                planoAluno.Desconto,
                planoAluno.DataInicio,
                planoAluno.DataVencimento,
                MapearStatusContrato(planoAluno.StatusPlano),
                planoAluno.TipoCobranca,
                planoAluno.DuracaoMeses);

            contrato.DataCancelamento = planoAluno.DataCancelamento;
            contrato.CriadoEm = planoAluno.DataCriacao;
            contrato.AtualizadoEm = planoAluno.DataAtualizacao;
            contrato.VincularPlanoAluno(planoAluno.Id);

            var contratoId = await _unitOfWork.BaseRepository<ContratoAluno>().CadastrarComRetorno(contrato);
            contrato.Id = contratoId;

            await RegistrarHistoricoContratoAsync(
                contrato.Id,
                TipoEventoContratoEnum.MigradoDoPlanoAluno,
                "Contrato canonico criado a partir do legado PlanoAluno.",
                origem,
                usuarioResponsavelId);

            if (planoAluno.StatusPlano == StatusPlanoEnum.Ativo)
            {
                await RegistrarHistoricoContratoAsync(
                    contrato.Id,
                    TipoEventoContratoEnum.Ativado,
                    "Contrato ativado a partir da migracao do legado.",
                    origem,
                    usuarioResponsavelId);
            }

            if (planoAluno.Congelado)
            {
                var congelamento = new CongelamentoContrato
                {
                    ContratoAlunoId = contrato.Id,
                    DataInicioCongelamento = planoAluno.DataCongelamento ?? DateTime.Now,
                    Motivo = "Migrado do legado PlanoAluno",
                    Observacao = "Congelamento reconstruido a partir do legado.",
                    CriadoEm = DateTime.Now
                };

                await _unitOfWork.BaseRepository<CongelamentoContrato>().Cadastrar(congelamento);
                await RegistrarHistoricoContratoAsync(
                    contrato.Id,
                    TipoEventoContratoEnum.Congelado,
                    "Congelamento reconstruido a partir do legado.",
                    origem,
                    usuarioResponsavelId);
            }

            if (planoAluno.StatusPlano == StatusPlanoEnum.Cancelado)
            {
                await RegistrarHistoricoContratoAsync(
                    contrato.Id,
                    TipoEventoContratoEnum.Cancelado,
                    "Cancelamento reconstruido a partir do legado.",
                    origem,
                    usuarioResponsavelId);
            }

            return contrato;
        }

        private async Task<PlanoAluno> CriarOuAtualizarPlanoAlunoCompatibilidadeAsync(
            ContratoAluno contrato,
            Domain.Entities.Generics.PlanosAcademia? planoOferta,
            PlanoAluno? planoExistente,
            string? observacao,
            StatusPlanoEnum? statusPlanoCompatibilidade)
        {
            planoOferta ??= await _unitOfWork.PlanosAcademiaRepository.BuscarPorIdAsync(contrato.PlanoId)
                ?? throw new InvalidOperationException("Plano nao encontrado para a projecao de compatibilidade.");

            var congelamentoAtivo = await _unitOfWork.CongelamentoContratoRepository.BuscarAtivoAsync(contrato.Id);
            var statusPlano = statusPlanoCompatibilidade ?? MapearStatusPlanoCompatibilidade(contrato.StatusContrato, congelamentoAtivo != null);

            var planoAluno = planoExistente;
            if (planoAluno == null && contrato.PlanoAlunoId.HasValue)
            {
                planoAluno = await _unitOfWork.PlanoAlunoRepository.BuscarPorIdAsync(contrato.PlanoAlunoId.Value);
            }

            if (planoAluno == null)
            {
                planoAluno = new PlanoAluno
                {
                    DataCriacao = DateTime.Now
                };

                planoAluno.AtualizarDados(
                    contrato.ClienteAcademiaId,
                    contrato.PlanoId,
                    contrato.ValorPlano,
                    contrato.ValorMatricula,
                    contrato.Desconto,
                    contrato.DataInicio,
                    contrato.DataFimVigencia,
                    statusPlano,
                    contrato.TipoCobranca,
                    contrato.DuracaoMeses);

                planoAluno.Congelado = congelamentoAtivo != null;
                planoAluno.DataCongelamento = congelamentoAtivo?.DataInicioCongelamento;
                planoAluno.DataCancelamento = contrato.DataCancelamento;

                var planoAlunoId = await _unitOfWork.BaseRepository<PlanoAluno>().CadastrarComRetorno(planoAluno);
                planoAluno.Id = planoAlunoId;
                contrato.VincularPlanoAluno(planoAlunoId);
                await _unitOfWork.BaseRepository<ContratoAluno>().Atualizar(contrato);
                return planoAluno;
            }

            planoAluno.AtualizarDados(
                contrato.ClienteAcademiaId,
                contrato.PlanoId,
                contrato.ValorPlano,
                contrato.ValorMatricula,
                contrato.Desconto,
                contrato.DataInicio,
                contrato.DataFimVigencia,
                statusPlano,
                contrato.TipoCobranca,
                contrato.DuracaoMeses);

            planoAluno.Congelado = congelamentoAtivo != null;
            planoAluno.DataCongelamento = congelamentoAtivo?.DataInicioCongelamento;
            planoAluno.DataCancelamento = contrato.DataCancelamento;
            planoAluno.DataAtualizacao = DateTime.Now;

            if (statusPlano is not StatusPlanoEnum.Cancelado and not StatusPlanoEnum.Expirado)
            {
                planoAluno.DataCancelamento = null;
            }

            await _unitOfWork.BaseRepository<PlanoAluno>().Atualizar(planoAluno);
            return planoAluno;
        }

        private async Task RegistrarHistoricoContratoAsync(
            long contratoAlunoId,
            TipoEventoContratoEnum tipoEvento,
            string descricao,
            string origem,
            string? usuarioResponsavelId)
        {
            await _unitOfWork.BaseRepository<HistoricoContrato>().Cadastrar(new HistoricoContrato
            {
                ContratoAlunoId = contratoAlunoId,
                TipoEvento = tipoEvento,
                Descricao = descricao,
                Origem = origem,
                CriadoEm = DateTime.Now,
                UsuarioResponsavelId = usuarioResponsavelId
            });
        }

        private async Task RegistrarHistoricoPlanoAlunoAsync(long planoAlunoId, string acao, string observacao)
        {
            var enabled = _legacyCompatibilityOptions.CurrentValue.HistoricoPlanoAlunoWriteEnabled;
            _legacyCompatibilityInstrumentation.TrackHistoricoPlanoAlunoWrite(planoAlunoId, acao, enabled);
            if (!enabled)
            {
                return;
            }

            await _unitOfWork.BaseRepository<HistoricoPlanoAluno>().Cadastrar(new HistoricoPlanoAluno
            {
                PlanoAlunoId = planoAlunoId,
                Acao = acao,
                Data = DateTime.Now,
                Observacao = observacao
            });
        }

        private static StatusContratoEnum MapearStatusContrato(StatusPlanoEnum statusPlano)
        {
            return statusPlano switch
            {
                StatusPlanoEnum.Ativo => StatusContratoEnum.Ativo,
                StatusPlanoEnum.Pendente => StatusContratoEnum.Rascunho,
                StatusPlanoEnum.Inadimplente => StatusContratoEnum.Suspenso,
                StatusPlanoEnum.Cancelado => StatusContratoEnum.Cancelado,
                StatusPlanoEnum.Expirado => StatusContratoEnum.Vencido,
                _ => StatusContratoEnum.Rascunho
            };
        }

        private static StatusPlanoEnum MapearStatusPlanoCompatibilidade(
            StatusContratoEnum statusContrato,
            bool congelamentoAtivo)
        {
            if (congelamentoAtivo)
            {
                return StatusPlanoEnum.Ativo;
            }

            return statusContrato switch
            {
                StatusContratoEnum.Ativo => StatusPlanoEnum.Ativo,
                StatusContratoEnum.Rascunho => StatusPlanoEnum.Pendente,
                StatusContratoEnum.Suspenso => StatusPlanoEnum.Inadimplente,
                StatusContratoEnum.Vencido => StatusPlanoEnum.Expirado,
                StatusContratoEnum.Cancelado => StatusPlanoEnum.Cancelado,
                _ => StatusPlanoEnum.Pendente
            };
        }
    }
}

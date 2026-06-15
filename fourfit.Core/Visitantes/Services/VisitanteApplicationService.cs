using fourfit.Core.Auth.Contracts;
using fourfit.Core.Auth.Exceptions;
using fourfit.Core.Auth.Operational;
using fourfit.Core.Visitantes.Contracts;
using fourfit.Domain.Entities;
using fourfit.Domain.Enumerables;
using fourfit.Domain.Intefaces;

namespace fourfit.Core.Visitantes.Services
{
    public sealed class VisitanteApplicationService : IVisitanteApplicationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public VisitanteApplicationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyCollection<VisitanteDto>> ListarAsync(
            ListarVisitantesQuery query,
            OperationalContextSnapshotDto operationalContext,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);
            ArgumentNullException.ThrowIfNull(operationalContext);

            var status = ParseStatus(query.Status, allowEmpty: true);

            var visitantes = await _unitOfWork.VisitantesRepository.BuscarTodosAsync(
                operationalContext.ActiveEmpresaId,
                operationalContext.ActiveEstabelecimentoId,
                query.Search,
                status);

            return visitantes.Select(MapVisitante).ToArray();
        }

        public async Task<VisitanteDto?> ObterPorIdAsync(
            long id,
            OperationalContextSnapshotDto operationalContext,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(operationalContext);

            var visitante = await _unitOfWork.VisitantesRepository.BuscarPorIdAsync(id);
            if (visitante == null)
                return null;

            EnsureVisitanteNoContextoAtivo(visitante, operationalContext);
            return MapVisitante(visitante);
        }

        public async Task<VisitanteDuplicidadeResultadoDto> ValidarDuplicidadeAsync(
            ValidarDuplicidadeVisitanteCommand command,
            OperationalContextSnapshotDto operationalContext,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);
            ArgumentNullException.ThrowIfNull(operationalContext);

            return await BuildDuplicidadeResultadoAsync(
                command.Telefone,
                command.Email,
                command.Documento,
                operationalContext.ActiveEmpresaId,
                command.IgnoreVisitanteId);
        }

        public async Task<VisitanteDto> CadastrarInternoAsync(
            CadastrarVisitanteCommand command,
            OperationalContextSnapshotDto operationalContext,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);
            ArgumentNullException.ThrowIfNull(operationalContext);

            ValidateCadastro(command);
            await ValidateResponsavelComercialAsync(
                command.ResponsavelComercialId,
                operationalContext.ActiveEmpresaId,
                operationalContext.ActiveEstabelecimentoId);

            var duplicidade = await BuildDuplicidadeResultadoAsync(
                command.Telefone,
                command.Email,
                command.Documento,
                operationalContext.ActiveEmpresaId);

            if (duplicidade.PossuiDuplicidade)
                throw new VisitanteDuplicidadeException(duplicidade);

            var visitante = new Visitante();
            visitante.RegistrarCaptacao(
                command.Nome,
                command.Telefone,
                command.Email,
                command.Documento,
                operationalContext.ActiveEmpresaId,
                operationalContext.ActiveEstabelecimentoId,
                command.Origem,
                command.ResponsavelComercialId,
                command.Observacao,
                VisitanteCanalCaptacaoEnum.Interno,
                VisitanteNormalization.NormalizePhone(command.Telefone),
                VisitanteNormalization.NormalizeEmail(command.Email),
                VisitanteNormalization.NormalizeDocument(command.Documento));

            var id = await _unitOfWork.VisitantesRepository.CadastrarComRetorno(visitante);
            var persisted = await _unitOfWork.VisitantesRepository.BuscarPorIdAsync(id)
                ?? throw new InvalidOperationException("Nao foi possivel carregar o visitante recem-cadastrado.");

            return MapVisitante(persisted);
        }

        public async Task<VisitanteDto> AtualizarStatusAsync(
            long id,
            AtualizarVisitanteStatusCommand command,
            OperationalContextSnapshotDto operationalContext,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);
            ArgumentNullException.ThrowIfNull(operationalContext);

            var visitante = await _unitOfWork.VisitantesRepository.BuscarPorId(id)
                ?? throw new KeyNotFoundException("Visitante nao encontrado.");

            EnsureVisitanteNoContextoAtivo(visitante, operationalContext);

            var novoStatus = ParseStatus(command.Status, allowEmpty: false)
                ?? throw new InvalidOperationException("Status do visitante e obrigatorio.");

            if (novoStatus == VisitanteStatusEnum.Convertido &&
                (!visitante.ClienteAcademiaId.HasValue || !visitante.PlanoAlunoId.HasValue))
            {
                throw new InvalidOperationException(
                    "Visitante so pode ser marcado como convertido pela rotina de aquisicao do plano.");
            }

            if (visitante.Status == VisitanteStatusEnum.Convertido &&
                novoStatus != VisitanteStatusEnum.Convertido)
            {
                throw new InvalidOperationException(
                    "Visitante convertido nao pode retornar para a jornada comercial.");
            }

            visitante.AtualizarStatus(novoStatus);

            if (!string.IsNullOrWhiteSpace(command.Observacao))
                visitante.AtualizarObservacao(command.Observacao);

            await _unitOfWork.VisitantesRepository.Atualizar(visitante);
            await _unitOfWork.CommitAsync();

            var persisted = await _unitOfWork.VisitantesRepository.BuscarPorIdAsync(id)
                ?? throw new InvalidOperationException("Nao foi possivel recarregar o visitante atualizado.");

            return MapVisitante(persisted);
        }

        public async Task<VisitanteLinkPublicoDto?> ObterLinkPublicoAsync(
            OperationalContextSnapshotDto operationalContext,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(operationalContext);

            var link = await _unitOfWork.VisitanteLinkPublicoRepository.BuscarAtivoAsync(
                operationalContext.ActiveEmpresaId,
                operationalContext.ActiveEstabelecimentoId);

            return link == null ? null : MapLinkPublico(link);
        }

        public async Task<VisitanteLinkPublicoDto> ConfigurarLinkPublicoAsync(
            ConfigurarLinkPublicoVisitanteCommand command,
            OperationalContextSnapshotDto operationalContext,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);
            ArgumentNullException.ThrowIfNull(operationalContext);

            ValidateLinkPublico(command);
            await ValidateResponsavelComercialAsync(
                command.ResponsavelComercialId,
                operationalContext.ActiveEmpresaId,
                operationalContext.ActiveEstabelecimentoId);

            var existente = await _unitOfWork.VisitanteLinkPublicoRepository.BuscarAtivoAsync(
                operationalContext.ActiveEmpresaId,
                operationalContext.ActiveEstabelecimentoId);

            if (existente == null)
            {
                existente = new VisitanteLinkPublico();
                existente.Registrar(
                    operationalContext.ActiveEmpresaId,
                    operationalContext.ActiveEstabelecimentoId,
                    command.ResponsavelComercialId,
                    command.OrigemPadrao,
                    GeneratePublicToken());

                var id = await _unitOfWork.VisitanteLinkPublicoRepository.CadastrarComRetorno(existente);
                existente = await _unitOfWork.VisitanteLinkPublicoRepository.BuscarPorIdAsync(id)
                    ?? throw new InvalidOperationException("Nao foi possivel recarregar o link publico configurado.");
            }
            else
            {
                existente.AtualizarConfiguracao(
                    command.ResponsavelComercialId,
                    command.OrigemPadrao,
                    command.RegenerarToken ? GeneratePublicToken() : null);

                await _unitOfWork.VisitanteLinkPublicoRepository.Atualizar(existente);
                await _unitOfWork.CommitAsync();

                existente = await _unitOfWork.VisitanteLinkPublicoRepository.BuscarPorIdAsync(existente.Id)
                    ?? throw new InvalidOperationException("Nao foi possivel recarregar o link publico configurado.");
            }

            return MapLinkPublico(existente);
        }

        public async Task<VisitanteFormularioPublicoDto?> ObterFormularioPublicoAsync(
            string token,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            var link = await _unitOfWork.VisitanteLinkPublicoRepository.BuscarPorTokenAsync(token);
            return link == null ? null : MapFormularioPublico(link);
        }

        public async Task<VisitanteCaptacaoPublicaDto> CadastrarPublicoAsync(
            string token,
            CadastrarVisitantePublicoCommand command,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(token))
                throw new KeyNotFoundException("O link publico informado nao esta disponivel.");

            ArgumentNullException.ThrowIfNull(command);
            ValidateCadastroPublico(command);

            var link = await _unitOfWork.VisitanteLinkPublicoRepository.BuscarPorTokenAsync(token)
                ?? throw new KeyNotFoundException("O link publico informado nao esta disponivel.");

            await ValidateResponsavelComercialAsync(
                link.ResponsavelComercialId,
                link.EmpresaId,
                link.EstabelecimentoId);

            var duplicidade = await BuildDuplicidadeResultadoAsync(
                command.Telefone,
                command.Email,
                documento: null,
                link.EmpresaId);

            if (duplicidade.PossuiDuplicidade)
                throw new VisitanteDuplicidadeException(duplicidade);

            var visitante = new Visitante();
            visitante.RegistrarCaptacao(
                command.Nome,
                command.Telefone,
                command.Email,
                documento: null,
                link.EmpresaId,
                link.EstabelecimentoId,
                link.OrigemPadrao,
                link.ResponsavelComercialId,
                command.Observacao,
                VisitanteCanalCaptacaoEnum.FormularioPublico,
                VisitanteNormalization.NormalizePhone(command.Telefone),
                VisitanteNormalization.NormalizeEmail(command.Email),
                documentoNormalizado: null);

            var id = await _unitOfWork.VisitantesRepository.CadastrarComRetorno(visitante);
            var persisted = await _unitOfWork.VisitantesRepository.BuscarPorIdAsync(id)
                ?? throw new InvalidOperationException("Nao foi possivel carregar o visitante recem-cadastrado.");

            return new VisitanteCaptacaoPublicaDto
            {
                VisitanteId = persisted.Id,
                Nome = persisted.Nome,
                Status = ToStatusLabel(persisted.Status),
                CanalCaptacao = ToCanalCaptacaoLabel(persisted.CanalCaptacao),
                DataCriacao = persisted.DataCriacao
            };
        }

        private async Task<VisitanteDuplicidadeResultadoDto> BuildDuplicidadeResultadoAsync(
            string? telefone,
            string? email,
            string? documento,
            int empresaId,
            long? ignoreVisitanteId = null)
        {
            var telefoneNormalizado = VisitanteNormalization.NormalizePhone(telefone);
            var emailNormalizado = VisitanteNormalization.NormalizeEmail(email);
            var documentoNormalizado = VisitanteNormalization.NormalizeDocument(documento);

            if (string.IsNullOrWhiteSpace(telefoneNormalizado) &&
                string.IsNullOrWhiteSpace(emailNormalizado) &&
                string.IsNullOrWhiteSpace(documentoNormalizado))
            {
                throw new InvalidOperationException(
                    "Informe ao menos telefone, e-mail ou documento para validar duplicidade.");
            }

            var visitantes = await _unitOfWork.VisitantesRepository.BuscarDuplicidadesAsync(
                empresaId,
                telefoneNormalizado,
                emailNormalizado,
                documentoNormalizado,
                ignoreVisitanteId);

            var clientes = await _unitOfWork.ClientesAcademiaRepository.BuscarDuplicidadesAsync(
                empresaId,
                telefoneNormalizado,
                emailNormalizado);

            var itens = visitantes
                .Select(MapVisitanteDuplicidade)
                .Concat(clientes.Select(MapClienteDuplicidade))
                .OrderByDescending(x => x.DataCadastro)
                .ToArray();

            return new VisitanteDuplicidadeResultadoDto
            {
                PossuiDuplicidade = itens.Length > 0,
                Itens = itens
            };
        }

        private async Task ValidateResponsavelComercialAsync(
            int responsavelComercialId,
            int empresaId,
            int estabelecimentoId)
        {
            if (responsavelComercialId <= 0)
                throw new InvalidOperationException("Responsavel comercial e obrigatorio.");

            var funcionario =
                await _unitOfWork.FuncionariosRepository.BuscarPorIdAsync(responsavelComercialId);

            if (funcionario == null)
                throw new InvalidOperationException("Responsavel comercial informado nao foi encontrado.");

            if (funcionario.EmpresaId != empresaId ||
                funcionario.EstabelecimentoId != estabelecimentoId)
            {
                throw new InvalidOperationException(
                    "Responsavel comercial precisa pertencer a unidade ativa configurada para este fluxo.");
            }

            if (funcionario.Ativo.HasValue && !funcionario.Ativo.Value)
                throw new InvalidOperationException("Responsavel comercial informado esta inativo.");
        }

        private static void ValidateCadastro(CadastrarVisitanteCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.Nome) ||
                string.IsNullOrWhiteSpace(command.Telefone) ||
                string.IsNullOrWhiteSpace(command.Origem))
            {
                throw new InvalidOperationException(
                    "Nome, telefone e origem sao obrigatorios para cadastrar o visitante.");
            }
        }

        private static void ValidateCadastroPublico(CadastrarVisitantePublicoCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.Nome) ||
                string.IsNullOrWhiteSpace(command.Telefone))
            {
                throw new InvalidOperationException(
                    "Nome e telefone sao obrigatorios para registrar seu interesse.");
            }
        }

        private static void ValidateLinkPublico(ConfigurarLinkPublicoVisitanteCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.OrigemPadrao))
            {
                throw new InvalidOperationException(
                    "Origem padrao e obrigatoria para configurar o link publico do visitante.");
            }

            if (command.ResponsavelComercialId <= 0)
            {
                throw new InvalidOperationException(
                    "Responsavel comercial e obrigatorio para configurar o link publico do visitante.");
            }
        }

        private static VisitanteDto MapVisitante(Visitante visitante)
        {
            return new VisitanteDto
            {
                Id = visitante.Id,
                Nome = visitante.Nome,
                Telefone = visitante.Telefone,
                Email = visitante.Email,
                Documento = visitante.Documento,
                EmpresaId = visitante.EmpresaId,
                EstabelecimentoId = visitante.EstabelecimentoId,
                Origem = visitante.Origem,
                ResponsavelComercialId = visitante.ResponsavelComercialId,
                ResponsavelComercialNome = visitante.ResponsavelComercial?.NomeFuncionario,
                Observacao = visitante.Observacao,
                Status = ToStatusLabel(visitante.Status),
                CanalCaptacao = ToCanalCaptacaoLabel(visitante.CanalCaptacao),
                UserId = visitante.UserId,
                ClienteAcademiaId = visitante.ClienteAcademiaId,
                PlanoAlunoId = visitante.PlanoAlunoId,
                DataCriacao = visitante.DataCriacao,
                DataAtualizacao = visitante.DataAtualizacao,
                DataConversao = visitante.DataConversao
            };
        }

        private static VisitanteLinkPublicoDto MapLinkPublico(VisitanteLinkPublico link)
        {
            return new VisitanteLinkPublicoDto
            {
                Id = link.Id,
                Token = link.Token,
                EmpresaId = link.EmpresaId,
                EstabelecimentoId = link.EstabelecimentoId,
                ResponsavelComercialId = link.ResponsavelComercialId,
                ResponsavelComercialNome = link.ResponsavelComercial?.NomeFuncionario,
                OrigemPadrao = link.OrigemPadrao,
                Ativo = link.Ativo,
                DataCriacao = link.DataCriacao,
                DataAtualizacao = link.DataAtualizacao
            };
        }

        private static VisitanteFormularioPublicoDto MapFormularioPublico(VisitanteLinkPublico link)
        {
            return new VisitanteFormularioPublicoDto
            {
                Token = link.Token,
                EmpresaNome = link.Empresa?.RazaoSocial?.Trim() ?? "FourFit",
                EstabelecimentoNome =
                    link.Estabelecimento?.NomeFantasia?.Trim() ??
                    link.Estabelecimento?.RazaoSocial?.Trim() ??
                    "Unidade FourFit",
                Origem = link.OrigemPadrao,
                ResponsavelComercialNome = link.ResponsavelComercial?.NomeFuncionario,
                Ativo = link.Ativo
            };
        }

        private static VisitanteDuplicidadeItemDto MapVisitanteDuplicidade(Visitante visitante)
        {
            return new VisitanteDuplicidadeItemDto
            {
                TipoCadastro = "VISITANTE",
                VisitanteId = visitante.Id,
                Nome = visitante.Nome,
                Telefone = visitante.Telefone,
                Email = visitante.Email,
                Documento = visitante.Documento,
                EstabelecimentoId = visitante.EstabelecimentoId,
                Situacao = ToStatusLabel(visitante.Status),
                DataCadastro = visitante.DataCriacao
            };
        }

        private static VisitanteDuplicidadeItemDto MapClienteDuplicidade(ClientesAcademia cliente)
        {
            return new VisitanteDuplicidadeItemDto
            {
                TipoCadastro = "CLIENTE_ACADEMIA",
                ClienteAcademiaId = cliente.Id,
                Nome = cliente.NomeCliente?.Trim() ?? string.Empty,
                Telefone = cliente.Contato,
                Email = cliente.Email,
                Documento = null,
                EstabelecimentoId = cliente.EstabelecimentoId,
                Situacao = "Aluno",
                DataCadastro = cliente.DataCadastro
            };
        }

        private static VisitanteStatusEnum? ParseStatus(string? value, bool allowEmpty)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                if (allowEmpty)
                    return null;

                throw new InvalidOperationException("Status do visitante e obrigatorio.");
            }

            return VisitanteNormalization.NormalizeToken(value) switch
            {
                "NOVO" => VisitanteStatusEnum.Novo,
                "CONTATADO" => VisitanteStatusEnum.Contatado,
                "AGENDADOEXPERIMENTAL" => VisitanteStatusEnum.AgendadoExperimental,
                "AGENDADOPARAEXPERIMENTAL" => VisitanteStatusEnum.AgendadoExperimental,
                "COMPARECEU" => VisitanteStatusEnum.Compareceu,
                "NAOCOMPARECEU" => VisitanteStatusEnum.NaoCompareceu,
                "CONVERTIDO" => VisitanteStatusEnum.Convertido,
                "PERDIDO" => VisitanteStatusEnum.Perdido,
                _ => throw new InvalidOperationException("Status do visitante invalido.")
            };
        }

        private static string ToStatusLabel(VisitanteStatusEnum status)
        {
            return status switch
            {
                VisitanteStatusEnum.AgendadoExperimental => "Agendado para Experimental",
                VisitanteStatusEnum.NaoCompareceu => "Nao Compareceu",
                _ => status.ToString()
            };
        }

        private static string ToCanalCaptacaoLabel(VisitanteCanalCaptacaoEnum canalCaptacao)
        {
            return canalCaptacao switch
            {
                VisitanteCanalCaptacaoEnum.FormularioPublico => "Formulario Publico",
                _ => "Interno"
            };
        }

        private static void EnsureVisitanteNoContextoAtivo(
            Visitante visitante,
            OperationalContextSnapshotDto operationalContext)
        {
            if (visitante.EmpresaId != operationalContext.ActiveEmpresaId ||
                visitante.EstabelecimentoId != operationalContext.ActiveEstabelecimentoId)
            {
                throw new AuthException(
                    AuthErrorCodes.NoContext,
                    "O visitante informado nao pertence a unidade ativa da sessao.");
            }
        }

        private static string GeneratePublicToken()
        {
            return Guid.NewGuid().ToString("N");
        }
    }
}

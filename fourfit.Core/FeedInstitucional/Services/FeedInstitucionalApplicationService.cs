using fourfit.Core.Auth.Operational;
using fourfit.Core.FeedInstitucional.Contracts;
using fourfit.Core.TurmasAula;
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;

namespace fourfit.Core.FeedInstitucional.Services
{
    public sealed class FeedInstitucionalApplicationService : IFeedInstitucionalApplicationService
    {
        private static readonly string[] CategoriasPermitidas = ["Cronograma", "Campanha", "Comunicado"];
        private const int MaxTituloLength = 160;
        private const int MaxConteudoLength = 2000;
        private const int MaxImagemUrlLength = 500;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IAlunoSelfServiceContextService _alunoSelfServiceContextService;
        private readonly IOperationalContextService _operationalContextService;

        public FeedInstitucionalApplicationService(
            IUnitOfWork unitOfWork,
            IAlunoSelfServiceContextService alunoSelfServiceContextService,
            IOperationalContextService operationalContextService)
        {
            _unitOfWork = unitOfWork;
            _alunoSelfServiceContextService = alunoSelfServiceContextService;
            _operationalContextService = operationalContextService;
        }

        public async Task<IReadOnlyCollection<FeedInstitucionalItemDto>> ListarParaAlunoAsync(
            int limit = 20,
            CancellationToken cancellationToken = default)
        {
            var context = await _alunoSelfServiceContextService.ResolveAsync(
                "unit.read",
                cancellationToken);

            var items = await _unitOfWork.FeedInstitucionalRepository.BuscarAtivosPorContextoAsync(
                context.OperationalContext.ActiveEmpresaId,
                context.OperationalContext.ActiveEstabelecimentoId,
                limit);

            return items.Select(MapItem).ToArray();
        }

        public async Task<IReadOnlyCollection<FeedInstitucionalItemDto>> ListarMeuFeedAlunoAsync(
            int limit = 20,
            CancellationToken cancellationToken = default)
        {
            var context = await _alunoSelfServiceContextService.ResolveAsync(
                "unit.read",
                cancellationToken);

            var autor = ResolveAutor(context.Session);
            var items = await _unitOfWork.FeedInstitucionalRepository.BuscarAtivosPorContextoEAutorAsync(
                context.OperationalContext.ActiveEmpresaId,
                context.OperationalContext.ActiveEstabelecimentoId,
                autor,
                limit);

            return items.Select(MapItem).ToArray();
        }

        public async Task<FeedInstitucionalItemDto> PublicarAsync(
            PublicarFeedInstitucionalCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var operationalContext = await _operationalContextService.RequireScopeAsync(
                "unit.turmas.write",
                cancellationToken: cancellationToken);

            if (string.IsNullOrWhiteSpace(command.Categoria) ||
                !CategoriasPermitidas.Contains(command.Categoria.Trim(), StringComparer.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Categoria da publicacao invalida.");
            }

            var titulo = NormalizeRequiredText(command.Titulo, "Titulo da publicacao e obrigatorio.", MaxTituloLength, "titulo");
            var conteudo = NormalizeRequiredText(command.Conteudo, "Conteudo da publicacao e obrigatorio.", MaxConteudoLength, "conteudo");
            var imagemUrl = NormalizeOptionalImageUrl(command.ImagemUrl);

            var item = new FeedInstitucionalItem();
            item.AtualizarDados(
                operationalContext.ActiveEmpresaId,
                operationalContext.ActiveEstabelecimentoId,
                command.Categoria,
                titulo,
                conteudo,
                ResolveAutor(operationalContext),
                imagemUrl,
                DateTime.Now,
                true);

            await _unitOfWork.FeedInstitucionalRepository.Cadastrar(item);

            var persisted = await _unitOfWork.FeedInstitucionalRepository.BuscarPorIdAsync(item.Id) ?? item;
            return MapItem(persisted);
        }

        public async Task<FeedInstitucionalItemDto> PublicarComoAlunoAsync(
            PublicarMeuFeedAlunoCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            var context = await _alunoSelfServiceContextService.ResolveAsync(
                "unit.read",
                cancellationToken);

            var conteudo = NormalizeRequiredText(command.Conteudo, "Conteudo do post e obrigatorio.", MaxConteudoLength, "conteudo");
            var imagemUrl = NormalizeOptionalImageUrl(command.ImagemUrl);
            var item = new FeedInstitucionalItem();
            item.AtualizarDados(
                context.OperationalContext.ActiveEmpresaId,
                context.OperationalContext.ActiveEstabelecimentoId,
                "Comunicado",
                BuildAlunoPostTitle(conteudo),
                conteudo,
                ResolveAutor(context.Session),
                imagemUrl,
                DateTime.Now,
                true);

            await _unitOfWork.FeedInstitucionalRepository.Cadastrar(item);

            var persisted = await _unitOfWork.FeedInstitucionalRepository.BuscarPorIdAsync(item.Id) ?? item;
            return MapItem(persisted);
        }

        private static string ResolveAutor(OperationalContextSnapshotDto operationalContext)
        {
            if (!string.IsNullOrWhiteSpace(operationalContext.Session.FullName))
            {
                return operationalContext.Session.FullName!;
            }

            if (!string.IsNullOrWhiteSpace(operationalContext.Session.Email))
            {
                return operationalContext.Session.Email!;
            }

            return "Equipe FourFit";
        }

        private static string ResolveAutor(Domain.Auth.Session.CurrentSessionContext session)
        {
            if (!string.IsNullOrWhiteSpace(session.FullName))
            {
                return session.FullName!;
            }

            if (!string.IsNullOrWhiteSpace(session.Email))
            {
                return session.Email!;
            }

            return "Aluno FourFit";
        }

        private static string NormalizeRequiredText(string? value, string errorMessage, int maxLength, string fieldLabel)
        {
            var normalized = value?.Trim();
            if (string.IsNullOrWhiteSpace(normalized))
            {
                throw new InvalidOperationException(errorMessage);
            }

            if (normalized.Length > maxLength)
            {
                throw new InvalidOperationException($"O {fieldLabel} informado excede o limite de {maxLength} caracteres.");
            }

            return normalized;
        }

        private static string? NormalizeOptionalImageUrl(string? value)
        {
            var normalized = value?.Trim();
            if (string.IsNullOrWhiteSpace(normalized))
            {
                return null;
            }

            if (normalized.Length > MaxImagemUrlLength)
            {
                throw new InvalidOperationException($"A imagem informada excede o limite de {MaxImagemUrlLength} caracteres.");
            }

            return normalized;
        }

        private static string BuildAlunoPostTitle(string conteudo)
        {
            var firstLine = conteudo
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));

            var source = string.IsNullOrWhiteSpace(firstLine) ? conteudo : firstLine;
            if (source.Length <= MaxTituloLength)
            {
                return source;
            }

            return $"{source[..(MaxTituloLength - 3)].TrimEnd()}...";
        }

        private static FeedInstitucionalItemDto MapItem(FeedInstitucionalItem item)
        {
            return new FeedInstitucionalItemDto
            {
                Id = item.Id,
                EmpresaId = item.EmpresaId,
                EstabelecimentoId = item.EstabelecimentoId,
                EstabelecimentoNomeFantasia = item.Estabelecimento?.NomeFantasia ?? string.Empty,
                Categoria = item.Categoria,
                Titulo = item.Titulo,
                Conteudo = item.Conteudo,
                AutorNome = item.AutorNome,
                ImagemUrl = item.ImagemUrl,
                DataPublicacao = item.DataPublicacao
            };
        }
    }
}

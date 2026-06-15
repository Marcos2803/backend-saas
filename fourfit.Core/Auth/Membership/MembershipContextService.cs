using fourfit.Core.Auth.Contracts;
using fourfit.Domain.Intefaces;
using fourfit.Domain.Intefaces.Base;

namespace fourfit.Core.Auth.Membership
{
    public sealed class MembershipContextService : IMembershipContextService
    {
        private static readonly string[] AllOperationalScopes =
        [
            "unit.read",
            "unit.clients.read",
            "unit.clients.write",
            "unit.visitors.read",
            "unit.visitors.write",
            "unit.visitors.convert",
            "unit.plans.read",
            "unit.plans.write",
            "unit.checkin.read",
            "unit.checkin.write",
            "unit.reservas.read",
            "unit.reservas.write",
            "unit.turmas.read",
            "unit.turmas.write",
            "unit.dashboard.read",
            "unit.finance.read",
            "unit.finance.write",
            "unit.staff.read",
            "unit.staff.write",
            "unit.funcionarios.read",
            "unit.funcionarios.write"
        ];

        private static readonly string[] ActiveProfilePriority =
        {
            "ADMINISTRADOR_EMPRESA",
            "ADMINISTRADOR_ACADEMIA",
            "MANAGER",
            "POWERUSER",
            "FUNCIONARIO",
            "ALUNO",
            "CLIENTE_ACADEMIA",
            "USUARIO",
            "VISITANTE",
            "GUEST"
        };

        private readonly IUsuariosRepository _usuariosRepository;
        private readonly IEmpresasRepository _empresasRepository;
        private readonly IUsuarioEstabelecimentoRepository _usuarioEstabelecimentoRepository;
        private readonly IEstabelecimentosRepository _estabelecimentosRepository;
        private readonly IFuncionariosRepository _funcionariosRepository;
        private readonly ICargosRepository _cargosRepository;
        private readonly IClientesAcademiaRepository _clientesAcademiaRepository;

        public MembershipContextService(
            IUsuariosRepository usuariosRepository,
            IEmpresasRepository empresasRepository,
            IUsuarioEstabelecimentoRepository usuarioEstabelecimentoRepository,
            IEstabelecimentosRepository estabelecimentosRepository,
            IFuncionariosRepository funcionariosRepository,
            ICargosRepository cargosRepository,
            IClientesAcademiaRepository clientesAcademiaRepository)
        {
            _usuariosRepository = usuariosRepository;
            _empresasRepository = empresasRepository;
            _usuarioEstabelecimentoRepository = usuarioEstabelecimentoRepository;
            _estabelecimentosRepository = estabelecimentosRepository;
            _funcionariosRepository = funcionariosRepository;
            _cargosRepository = cargosRepository;
            _clientesAcademiaRepository = clientesAcademiaRepository;
        }

        public Task<MembershipSnapshotDto> BuildAsync(string userId, CancellationToken cancellationToken = default)
        {
            return BuildAsync(userId, preferredContext: null, cancellationToken);
        }

        public async Task<MembershipSnapshotDto> BuildAsync(
            string userId,
            MembershipContextPreferenceDto? preferredContext,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("O userId e obrigatorio para montar o contexto de membership.", nameof(userId));

            var user = await _usuariosRepository.FindUserById(userId);
            if (user == null)
                throw new InvalidOperationException("Usuario nao encontrado para montagem do membership.");

            var roles = (await _usuariosRepository.GetRoles(user) ?? Array.Empty<string>())
                .Where(role => !string.IsNullOrWhiteSpace(role))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            var empresa = await _empresasRepository.BuscarPorUser(userId);
            var empresaIds = new HashSet<int>();
            if (empresa != null)
            {
                empresaIds.Add(empresa.EmpresaId);
            }

            var hasAdministrativeCompanyScope =
                roles.Any(role => string.Equals(role, "ADMINISTRADOR_EMPRESA", StringComparison.OrdinalIgnoreCase)) ||
                roles.Any(role => string.Equals(role, "ADMINISTRADOR_ACADEMIA", StringComparison.OrdinalIgnoreCase)) ||
                roles.Any(role => string.Equals(role, "MANAGER", StringComparison.OrdinalIgnoreCase)) ||
                roles.Any(role => string.Equals(role, "POWERUSER", StringComparison.OrdinalIgnoreCase));

            var vinculosAtivos = await _usuarioEstabelecimentoRepository.BuscarAtivosPorUsuarioAsync(userId);
            var funcionariosAtivos = await _funcionariosRepository.BuscarAtivosPorUsuarioAsync(userId);
            var assignments = new Dictionary<int, OperationalAssignmentDto>();

            foreach (var vinculo in vinculosAtivos.Where(v => v.EstabelecimentoId > 0))
            {
                var estabelecimento = await _estabelecimentosRepository.BuscarEstabelecimentoPorIdEmpresa(vinculo.EstabelecimentoId);
                if (estabelecimento == null)
                    continue;

                empresaIds.Add(estabelecimento.EmpresaId);

                assignments[vinculo.EstabelecimentoId] = new OperationalAssignmentDto
                {
                    EmpresaId = estabelecimento.EmpresaId,
                    EstabelecimentoId = vinculo.EstabelecimentoId,
                    CargoId = vinculo.CargoId > 0 ? vinculo.CargoId : null,
                    CargoNome = await ResolveCargoNomeAsync(vinculo.CargoId),
                    Scopes = ResolveScopes(roles, vinculo.CargoId > 0 ? await ResolveCargoNomeAsync(vinculo.CargoId) : null),
                    Source = "UsuarioEstabelecimento"
                };
            }

            foreach (var funcionario in funcionariosAtivos.Where(f => f.EstabelecimentoId > 0))
            {
                if (funcionario.EmpresaId > 0)
                {
                    empresaIds.Add(funcionario.EmpresaId);
                }

                if (assignments.TryGetValue(funcionario.EstabelecimentoId, out var existing))
                {
                    if (!existing.CargoId.HasValue && funcionario.CargoId > 0)
                    {
                        assignments[funcionario.EstabelecimentoId] = new OperationalAssignmentDto
                        {
                            EmpresaId = existing.EmpresaId,
                            EstabelecimentoId = existing.EstabelecimentoId,
                            CargoId = funcionario.CargoId,
                            CargoNome = await ResolveCargoNomeAsync(funcionario.CargoId),
                            Scopes = ResolveScopes(roles, await ResolveCargoNomeAsync(funcionario.CargoId)),
                            Source = existing.Source
                        };
                    }

                    continue;
                }

                assignments[funcionario.EstabelecimentoId] = new OperationalAssignmentDto
                {
                    EmpresaId = funcionario.EmpresaId,
                    EstabelecimentoId = funcionario.EstabelecimentoId,
                    CargoId = funcionario.CargoId > 0 ? funcionario.CargoId : null,
                    CargoNome = await ResolveCargoNomeAsync(funcionario.CargoId),
                    Scopes = ResolveScopes(roles, funcionario.CargoId > 0 ? await ResolveCargoNomeAsync(funcionario.CargoId) : null),
                    Source = "FuncionariosFallback"
                };
            }

            var isAlunoSelfService =
                roles.Any(role => string.Equals(role, "ALUNO", StringComparison.OrdinalIgnoreCase)) ||
                roles.Any(role => string.Equals(role, "CLIENTE_ACADEMIA", StringComparison.OrdinalIgnoreCase));

            if (isAlunoSelfService)
            {
                var clientesAcademia = await _clientesAcademiaRepository.BuscarTodosPorUsuarioOuEmailAsync(
                    userId,
                    user.Email);

                foreach (var clienteAcademia in clientesAcademia)
                {
                    if (clienteAcademia.EmpresaId <= 0 ||
                        clienteAcademia.EstabelecimentoId <= 0 ||
                        assignments.ContainsKey(clienteAcademia.EstabelecimentoId))
                    {
                        continue;
                    }

                    empresaIds.Add(clienteAcademia.EmpresaId);

                    assignments[clienteAcademia.EstabelecimentoId] = new OperationalAssignmentDto
                    {
                        EmpresaId = clienteAcademia.EmpresaId,
                        EstabelecimentoId = clienteAcademia.EstabelecimentoId,
                        CargoId = null,
                        CargoNome = null,
                        Scopes = ResolveScopes(roles, null),
                        Source = "ClienteAcademia"
                    };
                }
            }

            if (empresa != null && hasAdministrativeCompanyScope)
            {
                var estabelecimentosDaEmpresa = await _estabelecimentosRepository.BuscarAtivosPorEmpresaAsync(empresa.EmpresaId);
                foreach (var estabelecimento in estabelecimentosDaEmpresa)
                {
                    if (assignments.ContainsKey(estabelecimento.EstabelecimentoId))
                        continue;

                    assignments[estabelecimento.EstabelecimentoId] = new OperationalAssignmentDto
                    {
                        EmpresaId = empresa.EmpresaId,
                        EstabelecimentoId = estabelecimento.EstabelecimentoId,
                        CargoId = null,
                        CargoNome = null,
                        Scopes = ResolveScopes(roles, null),
                        Source = "EmpresaOwnership"
                    };
                }
            }

            var orderedAssignments = assignments.Values
                .OrderBy(a => a.EstabelecimentoId)
                .ToArray();

            var normalizedEstabelecimentoIds = orderedAssignments
                .Select(a => a.EstabelecimentoId)
                .ToArray();

            int? activeEstabelecimentoId = normalizedEstabelecimentoIds.Length == 1
                ? normalizedEstabelecimentoIds[0]
                : normalizedEstabelecimentoIds.FirstOrDefault();
            if (activeEstabelecimentoId == 0)
            {
                activeEstabelecimentoId = null;
            }

            var activeAssignment = activeEstabelecimentoId.HasValue
                ? orderedAssignments.FirstOrDefault(a => a.EstabelecimentoId == activeEstabelecimentoId.Value)
                : null;

            var normalizedEmpresaIds = empresaIds
                .OrderBy(id => id)
                .ToArray();

            int? activeEmpresaId = activeAssignment?.EmpresaId
                ?? empresa?.EmpresaId
                ?? normalizedEmpresaIds.FirstOrDefault();

            if (activeEmpresaId == 0)
            {
                activeEmpresaId = null;
            }

            var activeProfile = ResolveActiveProfile(roles);
            ApplyPreferredContext(
                preferredContext,
                roles,
                normalizedEmpresaIds,
                orderedAssignments,
                ref activeEmpresaId,
                ref activeEstabelecimentoId,
                ref activeProfile);

            activeAssignment = activeEstabelecimentoId.HasValue
                ? orderedAssignments.FirstOrDefault(a => a.EstabelecimentoId == activeEstabelecimentoId.Value)
                : null;

            var activeScopes = activeAssignment?.Scopes ?? ResolveScopes(roles, null);

            var fullName = string.Join(" ",
                new[] { user.PrimeiroNome, user.UltimoNome }
                    .Where(value => !string.IsNullOrWhiteSpace(value)))
                .Trim();

            return new MembershipSnapshotDto
            {
                UserId = user.Id,
                Email = user.Email,
                UserName = user.UserName,
                FullName = string.IsNullOrWhiteSpace(fullName) ? null : fullName,
                Roles = roles,
                EmpresaIds = normalizedEmpresaIds,
                EstabelecimentoIds = normalizedEstabelecimentoIds,
                ActiveEmpresaId = activeEmpresaId,
                ActiveEstabelecimentoId = activeEstabelecimentoId,
                ActiveProfile = activeProfile,
                ActiveCargoId = activeAssignment?.CargoId,
                ActiveCargoNome = activeAssignment?.CargoNome,
                Scopes = activeScopes,
                OperationalAssignments = orderedAssignments
            };
        }

        private static void ApplyPreferredContext(
            MembershipContextPreferenceDto? preferredContext,
            IReadOnlyCollection<string> roles,
            IReadOnlyCollection<int> empresaIds,
            IReadOnlyCollection<OperationalAssignmentDto> orderedAssignments,
            ref int? activeEmpresaId,
            ref int? activeEstabelecimentoId,
            ref string? activeProfile)
        {
            if (preferredContext == null)
                return;

            if (preferredContext.ActiveEstabelecimentoId.HasValue)
            {
                var preferredAssignment = orderedAssignments.FirstOrDefault(assignment =>
                    assignment.EstabelecimentoId == preferredContext.ActiveEstabelecimentoId.Value);

                if (preferredAssignment != null)
                {
                    activeEstabelecimentoId = preferredAssignment.EstabelecimentoId;
                    activeEmpresaId = preferredAssignment.EmpresaId;
                }
            }
            else if (preferredContext.ActiveEmpresaId.HasValue &&
                     empresaIds.Contains(preferredContext.ActiveEmpresaId.Value))
            {
                activeEmpresaId = preferredContext.ActiveEmpresaId.Value;
            }

            if (!string.IsNullOrWhiteSpace(preferredContext.ActiveProfile))
            {
                var preferredProfile = roles.FirstOrDefault(role =>
                    string.Equals(role, preferredContext.ActiveProfile, StringComparison.OrdinalIgnoreCase));

                if (!string.IsNullOrWhiteSpace(preferredProfile))
                {
                    activeProfile = preferredProfile;
                }
            }
        }

        public async Task<int?> BuscarEmpresaDoEstabelecimentoAsync(int estabelecimentoId, CancellationToken cancellationToken = default)
        {
            var estabelecimento = await _estabelecimentosRepository.BuscarEstabelecimentoPorIdEmpresa(estabelecimentoId);
            return estabelecimento?.EmpresaId;
        }

        private async Task<string?> ResolveCargoNomeAsync(int cargoId)
        {
            if (cargoId <= 0)
                return null;

            var cargo = await _cargosRepository.BuscarPorIdAsync(cargoId);
            return cargo?.Cargo;
        }

        private static string? ResolveActiveProfile(IReadOnlyCollection<string> roles)
        {
            foreach (var role in ActiveProfilePriority)
            {
                var match = roles.FirstOrDefault(current =>
                    string.Equals(current, role, StringComparison.OrdinalIgnoreCase));

                if (!string.IsNullOrWhiteSpace(match))
                    return match;
            }

            return roles.OrderBy(role => role, StringComparer.OrdinalIgnoreCase).FirstOrDefault();
        }

        private static IReadOnlyCollection<string> ResolveScopes(
            IReadOnlyCollection<string> roles,
            string? cargoNome)
        {
            var normalizedRoleSet = new HashSet<string>(
                roles.Where(role => !string.IsNullOrWhiteSpace(role)),
                StringComparer.OrdinalIgnoreCase);

            if (normalizedRoleSet.Contains("ADMINISTRADOR_EMPRESA") ||
                normalizedRoleSet.Contains("ADMINISTRADOR_ACADEMIA") ||
                normalizedRoleSet.Contains("MANAGER") ||
                normalizedRoleSet.Contains("POWERUSER"))
            {
                return AllOperationalScopes;
            }

            if (normalizedRoleSet.Contains("ALUNO") ||
                normalizedRoleSet.Contains("CLIENTE_ACADEMIA"))
            {
                return
                [
                    "unit.read",
                    "unit.plans.read",
                    "unit.checkin.read",
                    "unit.checkin.write",
                    "unit.reservas.read",
                    "unit.reservas.write",
                    "unit.turmas.read"
                ];
            }

            var scopes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "unit.read"
            };

            switch (NormalizeToken(cargoNome))
            {
                case "RECEPCAO":
                    scopes.UnionWith(
                    [
                        "unit.clients.read",
                        "unit.clients.write",
                        "unit.visitors.read",
                        "unit.visitors.write",
                        "unit.visitors.convert",
                        "unit.plans.read",
                        "unit.plans.write",
                        "unit.checkin.read",
                        "unit.checkin.write",
                        "unit.reservas.read",
                        "unit.reservas.write",
                        "unit.turmas.read",
                        "unit.dashboard.read",
                        "unit.finance.read",
                        "unit.finance.write"
                    ]);
                    break;

                case "COACH":
                    scopes.UnionWith(
                    [
                        "unit.clients.read",
                        "unit.visitors.read",
                        "unit.plans.read",
                        "unit.checkin.read",
                        "unit.checkin.write",
                        "unit.reservas.read",
                        "unit.reservas.write",
                        "unit.turmas.read",
                        "unit.turmas.write",
                        "unit.dashboard.read"
                    ]);
                    break;

                case "FUNCIONARIO":
                    scopes.UnionWith(
                    [
                        "unit.clients.read",
                        "unit.visitors.read",
                        "unit.visitors.write",
                        "unit.visitors.convert",
                        "unit.plans.read",
                        "unit.checkin.read",
                        "unit.reservas.read",
                        "unit.turmas.read"
                    ]);
                    break;

                default:
                    scopes.UnionWith(
                    [
                        "unit.clients.read",
                        "unit.visitors.read",
                        "unit.plans.read",
                        "unit.checkin.read",
                        "unit.reservas.read",
                        "unit.turmas.read"
                    ]);
                    break;
            }

            return scopes.OrderBy(scope => scope, StringComparer.OrdinalIgnoreCase).ToArray();
        }

        private static string NormalizeToken(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? string.Empty
                : value.Trim().ToUpperInvariant();
        }
    }
}

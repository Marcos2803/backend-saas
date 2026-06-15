using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace fourfit.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class firstcommit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cargos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cargo = table.Column<string>(type: "varchar(80)", nullable: false),
                    Descricao = table.Column<string>(type: "varchar(200)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cargos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClientesEnderecos",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Endereco = table.Column<string>(type: "varchar(50)", nullable: false),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    Bairro = table.Column<string>(type: "varchar(50)", nullable: false),
                    Cidade = table.Column<string>(type: "varchar(50)", nullable: false),
                    Estado = table.Column<string>(type: "varchar(2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientesEnderecos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClienteSistemaResultadoDashboards",
                columns: table => new
                {
                    ClientesAtivos = table.Column<int>(type: "int", nullable: false),
                    ClientesInativos = table.Column<int>(type: "int", nullable: false),
                    TotalClientes = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "ClientesSistema",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomeProprietario = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Site = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NomeFantasia = table.Column<string>(type: "varchar(50)", nullable: false),
                    DataCadastro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Cnpj = table.Column<string>(type: "varchar(14)", nullable: false),
                    CnpjMask = table.Column<string>(type: "varchar(18)", nullable: false),
                    Contato = table.Column<string>(type: "varchar(15)", nullable: false),
                    QuantidadeFuncionarios = table.Column<long>(type: "bigint", nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    Endereco = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    Bairro = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cidade = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CEP = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientesSistema", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClientesSistemasResultados",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomeFantasia = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiaPagamento = table.Column<long>(type: "bigint", nullable: false),
                    ValorString = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Valores = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Tipo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientesSistemasResultados", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConfiguracaoFinanceiraEstabelecimento",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpresaId = table.Column<long>(type: "bigint", nullable: false),
                    EstabelecimentoId = table.Column<long>(type: "bigint", nullable: false),
                    DiaFechamento = table.Column<int>(type: "int", nullable: false),
                    DiaVencimentoPadrao = table.Column<int>(type: "int", nullable: false),
                    GerarMatriculaSeparada = table.Column<bool>(type: "bit", nullable: false),
                    PermitirDescontoManual = table.Column<bool>(type: "bit", nullable: false),
                    ParceiroReceitaModo = table.Column<int>(type: "int", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfiguracaoFinanceiraEstabelecimento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContaPagar",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpresaId = table.Column<long>(type: "bigint", nullable: false),
                    EstabelecimentoId = table.Column<long>(type: "bigint", nullable: false),
                    Descricao = table.Column<string>(type: "varchar(300)", nullable: false),
                    CategoriaFinanceira = table.Column<int>(type: "int", nullable: false),
                    StatusContaPagar = table.Column<int>(type: "int", nullable: false),
                    ValorOriginal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorPago = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DataCompetencia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataVencimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataPagamento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FornecedorNome = table.Column<string>(type: "varchar(180)", nullable: false),
                    Observacao = table.Column<string>(type: "varchar(600)", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContaPagar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EnderecoEstabelecimentos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cep = table.Column<string>(type: "VARCHAR(20)", nullable: false),
                    Rua = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    Bairro = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    Cidade = table.Column<string>(type: "VARCHAR(50)", nullable: false),
                    Estado = table.Column<string>(type: "VARCHAR(2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnderecoEstabelecimentos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Generos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "varchar(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Generos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LogsError",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataLog = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Message = table.Column<string>(type: "varchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogsError", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Modalidades",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descricao = table.Column<string>(type: "varchar(120)", nullable: false),
                    PermiteCheckin = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Status = table.Column<string>(type: "varchar(30)", nullable: false, defaultValue: "Ativo")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modalidades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PartnerCheckinMapping",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Provider = table.Column<int>(type: "int", nullable: false),
                    CheckinId = table.Column<long>(type: "bigint", nullable: false),
                    ExternalCheckinId = table.Column<string>(type: "varchar(150)", nullable: true),
                    ValidationToken = table.Column<string>(type: "varchar(250)", nullable: true),
                    ExternalStatus = table.Column<string>(type: "varchar(60)", nullable: true),
                    LastSyncedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartnerCheckinMapping", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PartnerClassMapping",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Provider = table.Column<int>(type: "int", nullable: false),
                    TurmaAulaId = table.Column<long>(type: "bigint", nullable: false),
                    GradeHorarioId = table.Column<long>(type: "bigint", nullable: true),
                    ExternalEventId = table.Column<string>(type: "varchar(150)", nullable: true),
                    ExternalOccurrenceId = table.Column<string>(type: "varchar(150)", nullable: true),
                    ExternalStatus = table.Column<string>(type: "varchar(60)", nullable: true),
                    SyncStatus = table.Column<int>(type: "int", nullable: false),
                    LastSyncedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartnerClassMapping", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PartnerIntegrationConfig",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    EstabelecimentoId = table.Column<int>(type: "int", nullable: false),
                    Provider = table.Column<int>(type: "int", nullable: false),
                    Enabled = table.Column<bool>(type: "bit", nullable: false),
                    ExternalPlaceId = table.Column<string>(type: "varchar(120)", nullable: true),
                    PartnerApiKey = table.Column<string>(type: "varchar(300)", nullable: true),
                    PlaceApiKey = table.Column<string>(type: "varchar(300)", nullable: true),
                    ClientId = table.Column<string>(type: "varchar(180)", nullable: true),
                    ClientSecret = table.Column<string>(type: "varchar(300)", nullable: true),
                    WebhookSecret = table.Column<string>(type: "varchar(300)", nullable: true),
                    HasSlotConfirmation = table.Column<bool>(type: "bit", nullable: false),
                    Timezone = table.Column<string>(type: "varchar(80)", nullable: true),
                    SyncClasses = table.Column<bool>(type: "bit", nullable: false),
                    SyncReservations = table.Column<bool>(type: "bit", nullable: false),
                    SyncCheckins = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartnerIntegrationConfig", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PartnerMemberMapping",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Provider = table.Column<int>(type: "int", nullable: false),
                    ExternalMemberId = table.Column<string>(type: "varchar(150)", nullable: true),
                    ClienteAcademiaId = table.Column<long>(type: "bigint", nullable: false),
                    Email = table.Column<string>(type: "varchar(180)", nullable: true),
                    Document = table.Column<string>(type: "varchar(40)", nullable: true),
                    Status = table.Column<string>(type: "varchar(60)", nullable: true),
                    LastSeenAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartnerMemberMapping", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PartnerReservationMapping",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Provider = table.Column<int>(type: "int", nullable: false),
                    ReservaAulaId = table.Column<long>(type: "bigint", nullable: false),
                    ExternalReservationId = table.Column<string>(type: "varchar(150)", nullable: true),
                    ExternalMemberId = table.Column<string>(type: "varchar(150)", nullable: true),
                    ExternalStatus = table.Column<string>(type: "varchar(60)", nullable: true),
                    LastSyncedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartnerReservationMapping", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PartnerWebhookLog",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Provider = table.Column<int>(type: "int", nullable: false),
                    ConfigId = table.Column<long>(type: "bigint", nullable: true),
                    EstabelecimentoId = table.Column<int>(type: "int", nullable: true),
                    EventType = table.Column<string>(type: "varchar(120)", nullable: true),
                    ExternalEventId = table.Column<string>(type: "varchar(150)", nullable: true),
                    IdempotencyKey = table.Column<string>(type: "varchar(180)", nullable: true),
                    Payload = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Processed = table.Column<bool>(type: "bit", nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ErrorMessage = table.Column<string>(type: "varchar(500)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartnerWebhookLog", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlanosAcademia",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "varchar(100)", nullable: false),
                    Descricao = table.Column<string>(type: "varchar(250)", nullable: false),
                    ValorBase = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DuracaoMeses = table.Column<int>(type: "int", nullable: false),
                    LimiteAulasSemana = table.Column<int>(type: "int", nullable: false),
                    AcessoLivre = table.Column<bool>(type: "bit", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanosAcademia", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProfilesResultados",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UltimoNome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CaminhoAvatar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Avatar = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    RoleId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Roles = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnderecoId = table.Column<long>(type: "bigint", nullable: false),
                    Endereco = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    Bairro = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cidade = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GeneroId = table.Column<int>(type: "int", nullable: false),
                    Genero = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfilesResultados", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ServicosPc",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomeServico = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServicosPc", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StatusAgendamento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusName = table.Column<string>(type: "varchar(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatusAgendamento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoBlobs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tipo = table.Column<string>(type: "varchar(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoBlobs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoConta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tipo = table.Column<string>(type: "varchar(50)", nullable: false),
                    Descricao = table.Column<string>(type: "varchar(200)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoConta", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoServicos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoServicos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoUsuarioContrato",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoContrato = table.Column<string>(type: "Varchar(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoUsuarioContrato", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UsuarioEstabelecimentoCargosLst",
                columns: table => new
                {
                    CargoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cargo = table.Column<string>(type: "varchar(50)", nullable: false),
                    Descricao = table.Column<string>(type: "varchar(200)", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuarioEstabelecimentoCargosLst", x => x.CargoId);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClientesBlobs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoBlobsId = table.Column<int>(type: "int", nullable: true),
                    Blobs = table.Column<byte[]>(type: "varbinary(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientesBlobs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientesBlobs_TipoBlobs_TipoBlobsId",
                        column: x => x.TipoBlobsId,
                        principalTable: "TipoBlobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DataCadastro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PrimeiroNome = table.Column<string>(type: "varchar(100)", nullable: false),
                    UltimoNome = table.Column<string>(type: "varchar(100)", nullable: false),
                    TipoContaId = table.Column<int>(type: "int", nullable: false),
                    isDeletado = table.Column<bool>(type: "bit", nullable: false),
                    GenerosId = table.Column<int>(type: "int", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "varchar(100)", maxLength: 256, nullable: false),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Generos_GenerosId",
                        column: x => x.GenerosId,
                        principalTable: "Generos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_TipoConta_TipoContaId",
                        column: x => x.TipoContaId,
                        principalTable: "TipoConta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClienteSistemaFinanceiro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Valores = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IdTipoConta = table.Column<int>(type: "int", nullable: false),
                    DiaPagamento = table.Column<long>(type: "bigint", nullable: false),
                    IdClienteSistema = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClienteSistemaFinanceiro", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClienteSistemaFinanceiro_ClientesSistema_IdClienteSistema",
                        column: x => x.IdClienteSistema,
                        principalTable: "ClientesSistema",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClienteSistemaFinanceiro_TipoConta_IdTipoConta",
                        column: x => x.IdTipoConta,
                        principalTable: "TipoConta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClienteSistemaUsuarios",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IdClienteSistema = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClienteSistemaUsuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClienteSistemaUsuarios_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClienteSistemaUsuarios_ClientesSistema_IdClienteSistema",
                        column: x => x.IdClienteSistema,
                        principalTable: "ClientesSistema",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Empresas",
                columns: table => new
                {
                    EmpresaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RazaoSocial = table.Column<string>(type: "varchar(50)", nullable: false),
                    ProprietarioNome = table.Column<string>(type: "varchar(50)", nullable: false),
                    CNPJ = table.Column<string>(type: "varchar(18)", nullable: false),
                    Telefone = table.Column<string>(type: "varchar(15)", nullable: false),
                    Email = table.Column<string>(type: "varchar(50)", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DataAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Logo = table.Column<byte[]>(type: "varbinary(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empresas", x => x.EmpresaId);
                    table.ForeignKey(
                        name: "FK_Empresas_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Profiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CaminhoAvatar = table.Column<string>(type: "varchar(255)", nullable: true),
                    BlobId = table.Column<long>(type: "bigint", nullable: true),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    EnderecoId = table.Column<long>(type: "bigint", nullable: true),
                    GenerosId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Profiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Profiles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Profiles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Profiles_ClientesBlobs_BlobId",
                        column: x => x.BlobId,
                        principalTable: "ClientesBlobs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Profiles_ClientesEnderecos_EnderecoId",
                        column: x => x.EnderecoId,
                        principalTable: "ClientesEnderecos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Profiles_Generos_GenerosId",
                        column: x => x.GenerosId,
                        principalTable: "Generos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "TipoUsuario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IdTipoUsuarioContrato = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoUsuario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TipoUsuario_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TipoUsuario_TipoUsuarioContrato_IdTipoUsuarioContrato",
                        column: x => x.IdTipoUsuarioContrato,
                        principalTable: "TipoUsuarioContrato",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Estabelecimentos",
                columns: table => new
                {
                    EstabelecimentoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomeFantasia = table.Column<string>(type: "varchar(50)", nullable: false),
                    RazaoSocial = table.Column<string>(type: "varchar(50)", nullable: false),
                    CNPJ = table.Column<string>(type: "varchar(18)", nullable: false),
                    Telefone = table.Column<string>(type: "varchar(15)", nullable: false),
                    Email = table.Column<string>(type: "varchar(50)", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DataAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    EnderecoEstabelecimentosId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estabelecimentos", x => x.EstabelecimentoId);
                    table.ForeignKey(
                        name: "FK_Estabelecimentos_Empresas_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresas",
                        principalColumn: "EmpresaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Estabelecimentos_EnderecoEstabelecimentos_EnderecoEstabelecimentosId",
                        column: x => x.EnderecoEstabelecimentosId,
                        principalTable: "EnderecoEstabelecimentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClientesAcademia",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomeCliente = table.Column<string>(type: "varchar(50)", nullable: false),
                    DataCadastro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Contato = table.Column<string>(type: "varchar(15)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    EstabelecimentoId = table.Column<int>(type: "int", nullable: false),
                    ClientesSistemaId = table.Column<long>(type: "bigint", nullable: false),
                    Endereco = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    Bairro = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cidade = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CEP = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientesAcademia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClientesAcademia_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientesAcademia_ClientesSistema_ClientesSistemaId",
                        column: x => x.ClientesSistemaId,
                        principalTable: "ClientesSistema",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClientesAcademia_Empresas_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresas",
                        principalColumn: "EmpresaId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientesAcademia_Estabelecimentos_EstabelecimentoId",
                        column: x => x.EstabelecimentoId,
                        principalTable: "Estabelecimentos",
                        principalColumn: "EstabelecimentoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Funcionarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Foto = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    NomeFuncionario = table.Column<string>(type: "varchar(50)", nullable: false),
                    Rg = table.Column<string>(type: "varchar(12)", nullable: false),
                    Cpf_Cnpj = table.Column<string>(type: "varchar(20)", nullable: false),
                    DataNascimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Celular = table.Column<string>(type: "varchar(15)", nullable: false),
                    Email = table.Column<string>(type: "varchar(100)", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
                    Endereço = table.Column<string>(type: "varchar(200)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CargoId = table.Column<int>(type: "int", nullable: false),
                    EmpresaId = table.Column<int>(type: "int", nullable: false),
                    EstabelecimentoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Funcionarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Funcionarios_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Funcionarios_Cargos_CargoId",
                        column: x => x.CargoId,
                        principalTable: "Cargos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Funcionarios_Empresas_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresas",
                        principalColumn: "EmpresaId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Funcionarios_Estabelecimentos_EstabelecimentoId",
                        column: x => x.EstabelecimentoId,
                        principalTable: "Estabelecimentos",
                        principalColumn: "EstabelecimentoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ServicosEstalecimentos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Servico = table.Column<string>(type: "varchar(50)", nullable: false),
                    EstalecimentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServicosEstalecimentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServicosEstalecimentos_Estabelecimentos_EstalecimentId",
                        column: x => x.EstalecimentId,
                        principalTable: "Estabelecimentos",
                        principalColumn: "EstabelecimentoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UsuarioEstabelecimento",
                columns: table => new
                {
                    UsuarioEstabelecimentoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    EstabelecimentoId = table.Column<int>(type: "int", nullable: false),
                    CargoId = table.Column<int>(type: "int", nullable: false),
                    DataCadastro = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DataAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuarioEstabelecimento", x => x.UsuarioEstabelecimentoId);
                    table.ForeignKey(
                        name: "FK_UsuarioEstabelecimento_AspNetUsers_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UsuarioEstabelecimento_Estabelecimentos_EstabelecimentoId",
                        column: x => x.EstabelecimentoId,
                        principalTable: "Estabelecimentos",
                        principalColumn: "EstabelecimentoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UsuarioEstabelecimento_UsuarioEstabelecimentoCargosLst_CargoId",
                        column: x => x.CargoId,
                        principalTable: "UsuarioEstabelecimentoCargosLst",
                        principalColumn: "CargoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Agendamentos",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClienteAcademiaId = table.Column<long>(type: "bigint", nullable: false),
                    ClienteSistemaId = table.Column<long>(type: "bigint", nullable: false),
                    DataAgendamento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Hora = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Dia = table.Column<int>(type: "int", nullable: false),
                    Semana = table.Column<string>(type: "varchar(30)", nullable: false),
                    Mes = table.Column<string>(type: "varchar(30)", nullable: false),
                    Ano = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    TipoServicoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agendamentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Agendamentos_ClientesAcademia_ClienteAcademiaId",
                        column: x => x.ClienteAcademiaId,
                        principalTable: "ClientesAcademia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Agendamentos_ClientesSistema_ClienteSistemaId",
                        column: x => x.ClienteSistemaId,
                        principalTable: "ClientesSistema",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Agendamentos_StatusAgendamento_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusAgendamento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Agendamentos_TipoServicos_TipoServicoId",
                        column: x => x.TipoServicoId,
                        principalTable: "TipoServicos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlanoAluno",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlunoAcademiaId = table.Column<long>(type: "bigint", nullable: false),
                    PlanoId = table.Column<long>(type: "bigint", nullable: false),
                    ValorPlano = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ValorMatricula = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Desconto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DataInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataVencimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataCancelamento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusPlano = table.Column<int>(type: "int", nullable: false),
                    Congelado = table.Column<bool>(type: "bit", nullable: false),
                    DataCongelamento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TipoCobranca = table.Column<int>(type: "int", nullable: false),
                    DuracaoMeses = table.Column<int>(type: "int", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanoAluno", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanoAluno_ClientesAcademia_AlunoAcademiaId",
                        column: x => x.AlunoAcademiaId,
                        principalTable: "ClientesAcademia",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PlanoAluno_PlanosAcademia_PlanoId",
                        column: x => x.PlanoId,
                        principalTable: "PlanosAcademia",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FuncionarioServicos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Preco = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Duracao = table.Column<TimeSpan>(type: "time", nullable: false),
                    FuncionarioId = table.Column<int>(type: "int", nullable: false),
                    ServicoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FuncionarioServicos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FuncionarioServicos_Funcionarios_FuncionarioId",
                        column: x => x.FuncionarioId,
                        principalTable: "Funcionarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FuncionarioServicos_ServicosPc_ServicoId",
                        column: x => x.ServicoId,
                        principalTable: "ServicosPc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GradeHorario",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EstabelecimentoId = table.Column<int>(type: "int", nullable: false),
                    ModalidadeId = table.Column<long>(type: "bigint", nullable: false),
                    FuncionarioId = table.Column<int>(type: "int", nullable: false),
                    Titulo = table.Column<string>(type: "varchar(120)", nullable: false),
                    Descricao = table.Column<string>(type: "varchar(300)", nullable: true),
                    DataInicioVigencia = table.Column<DateTime>(type: "date", nullable: false),
                    DataFimVigencia = table.Column<DateTime>(type: "date", nullable: true),
                    CapacidadeMaxima = table.Column<int>(type: "int", nullable: false),
                    PermiteListaEspera = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Ativa = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradeHorario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GradeHorario_Estabelecimentos_EstabelecimentoId",
                        column: x => x.EstabelecimentoId,
                        principalTable: "Estabelecimentos",
                        principalColumn: "EstabelecimentoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GradeHorario_Funcionarios_FuncionarioId",
                        column: x => x.FuncionarioId,
                        principalTable: "Funcionarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GradeHorario_Modalidades_ModalidadeId",
                        column: x => x.ModalidadeId,
                        principalTable: "Modalidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GradeHorarioItem",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EstabelecimentoId = table.Column<int>(type: "int", nullable: false),
                    ModalidadeId = table.Column<long>(type: "bigint", nullable: false),
                    FuncionarioId = table.Column<int>(type: "int", nullable: false),
                    Titulo = table.Column<string>(type: "varchar(120)", nullable: false),
                    Descricao = table.Column<string>(type: "varchar(300)", nullable: true),
                    DiaSemana = table.Column<int>(type: "int", nullable: false),
                    HoraInicio = table.Column<TimeSpan>(type: "time", nullable: false),
                    HoraFim = table.Column<TimeSpan>(type: "time", nullable: false),
                    DataInicioVigencia = table.Column<DateTime>(type: "date", nullable: false),
                    DataFimVigencia = table.Column<DateTime>(type: "date", nullable: true),
                    CapacidadeMaxima = table.Column<int>(type: "int", nullable: false),
                    PermiteListaEspera = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Ativa = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradeHorarioItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GradeHorarioItem_Estabelecimentos_EstabelecimentoId",
                        column: x => x.EstabelecimentoId,
                        principalTable: "Estabelecimentos",
                        principalColumn: "EstabelecimentoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GradeHorarioItem_Funcionarios_FuncionarioId",
                        column: x => x.FuncionarioId,
                        principalTable: "Funcionarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GradeHorarioItem_Modalidades_ModalidadeId",
                        column: x => x.ModalidadeId,
                        principalTable: "Modalidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContaReceber",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpresaId = table.Column<long>(type: "bigint", nullable: false),
                    EstabelecimentoId = table.Column<long>(type: "bigint", nullable: false),
                    ClienteAcademiaId = table.Column<long>(type: "bigint", nullable: true),
                    PlanoAlunoId = table.Column<long>(type: "bigint", nullable: true),
                    Descricao = table.Column<string>(type: "varchar(300)", nullable: false),
                    OrigemReceita = table.Column<int>(type: "int", nullable: false),
                    CategoriaReceita = table.Column<int>(type: "int", nullable: false),
                    StatusContaReceber = table.Column<int>(type: "int", nullable: false),
                    ValorPlano = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorMatricula = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorBruto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorDesconto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorJuros = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorMulta = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorTaxaParceiro = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorLiquido = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorAberto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DataCompetencia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataVencimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataEmissao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataCancelamento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DataBaixa = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReferenciaExterna = table.Column<string>(type: "varchar(150)", nullable: true),
                    Observacao = table.Column<string>(type: "varchar(600)", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContaReceber", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContaReceber_ClientesAcademia_ClienteAcademiaId",
                        column: x => x.ClienteAcademiaId,
                        principalTable: "ClientesAcademia",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ContaReceber_PlanoAluno_PlanoAlunoId",
                        column: x => x.PlanoAlunoId,
                        principalTable: "PlanoAluno",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "HistoricoPlanoAluno",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlanoAlunoId = table.Column<long>(type: "bigint", nullable: false),
                    Acao = table.Column<string>(type: "varchar(60)", nullable: false),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Observacao = table.Column<string>(type: "varchar(250)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoricoPlanoAluno", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistoricoPlanoAluno_PlanoAluno_PlanoAlunoId",
                        column: x => x.PlanoAlunoId,
                        principalTable: "PlanoAluno",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GradeHorarioDiaSemana",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GradeHorarioId = table.Column<long>(type: "bigint", nullable: false),
                    DiaSemana = table.Column<int>(type: "int", nullable: false),
                    HoraInicio = table.Column<TimeSpan>(type: "time", nullable: false),
                    HoraFim = table.Column<TimeSpan>(type: "time", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradeHorarioDiaSemana", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GradeHorarioDiaSemana_GradeHorario_GradeHorarioId",
                        column: x => x.GradeHorarioId,
                        principalTable: "GradeHorario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TurmaAula",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GradeHorarioId = table.Column<long>(type: "bigint", nullable: true),
                    EstabelecimentoId = table.Column<int>(type: "int", nullable: false),
                    ModalidadeId = table.Column<long>(type: "bigint", nullable: false),
                    FuncionarioId = table.Column<int>(type: "int", nullable: false),
                    Titulo = table.Column<string>(type: "varchar(120)", nullable: false),
                    Descricao = table.Column<string>(type: "varchar(300)", nullable: true),
                    DataAula = table.Column<DateTime>(type: "date", nullable: false),
                    HoraInicio = table.Column<TimeSpan>(type: "time", nullable: false),
                    HoraFim = table.Column<TimeSpan>(type: "time", nullable: false),
                    CapacidadeMaxima = table.Column<int>(type: "int", nullable: false),
                    PermiteListaEspera = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Ativa = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TurmaAula", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TurmaAula_Estabelecimentos_EstabelecimentoId",
                        column: x => x.EstabelecimentoId,
                        principalTable: "Estabelecimentos",
                        principalColumn: "EstabelecimentoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TurmaAula_Funcionarios_FuncionarioId",
                        column: x => x.FuncionarioId,
                        principalTable: "Funcionarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TurmaAula_GradeHorario_GradeHorarioId",
                        column: x => x.GradeHorarioId,
                        principalTable: "GradeHorario",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TurmaAula_Modalidades_ModalidadeId",
                        column: x => x.ModalidadeId,
                        principalTable: "Modalidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Recebimento",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContaReceberId = table.Column<long>(type: "bigint", nullable: false),
                    MetodoPagamento = table.Column<int>(type: "int", nullable: false),
                    ValorRecebido = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorDescontoAplicado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorJurosAplicado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorMultaAplicada = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValorLiquidoRecebido = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DataRecebimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ComprovanteReferencia = table.Column<string>(type: "varchar(180)", nullable: true),
                    Observacao = table.Column<string>(type: "varchar(600)", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recebimento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recebimento_ContaReceber_ContaReceberId",
                        column: x => x.ContaReceberId,
                        principalTable: "ContaReceber",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReservaAula",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TurmaAulaId = table.Column<long>(type: "bigint", nullable: false),
                    ClienteAcademiaId = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<string>(type: "varchar(30)", nullable: false),
                    DataReserva = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Observacao = table.Column<string>(type: "varchar(300)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservaAula", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReservaAula_ClientesAcademia_ClienteAcademiaId",
                        column: x => x.ClienteAcademiaId,
                        principalTable: "ClientesAcademia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReservaAula_TurmaAula_TurmaAulaId",
                        column: x => x.TurmaAulaId,
                        principalTable: "TurmaAula",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MovimentoCaixa",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmpresaId = table.Column<long>(type: "bigint", nullable: false),
                    EstabelecimentoId = table.Column<long>(type: "bigint", nullable: false),
                    TipoMovimento = table.Column<int>(type: "int", nullable: false),
                    CategoriaFinanceira = table.Column<int>(type: "int", nullable: false),
                    OrigemMovimento = table.Column<int>(type: "int", nullable: false),
                    ContaReceberId = table.Column<long>(type: "bigint", nullable: true),
                    ContaPagarId = table.Column<long>(type: "bigint", nullable: true),
                    RecebimentoId = table.Column<long>(type: "bigint", nullable: true),
                    Descricao = table.Column<string>(type: "varchar(300)", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DataMovimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Competencia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Observacao = table.Column<string>(type: "varchar(600)", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimentoCaixa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MovimentoCaixa_ContaPagar_ContaPagarId",
                        column: x => x.ContaPagarId,
                        principalTable: "ContaPagar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MovimentoCaixa_ContaReceber_ContaReceberId",
                        column: x => x.ContaReceberId,
                        principalTable: "ContaReceber",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MovimentoCaixa_Recebimento_RecebimentoId",
                        column: x => x.RecebimentoId,
                        principalTable: "Recebimento",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Checkin",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClienteAcademiaId = table.Column<long>(type: "bigint", nullable: false),
                    EstabelecimentoId = table.Column<int>(type: "int", nullable: false),
                    TurmaAulaId = table.Column<long>(type: "bigint", nullable: true),
                    ReservaAulaId = table.Column<long>(type: "bigint", nullable: true),
                    DataHoraCheckin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "varchar(30)", nullable: false),
                    Origem = table.Column<string>(type: "varchar(30)", nullable: false),
                    Observacao = table.Column<string>(type: "varchar(300)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Checkin", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Checkin_ClientesAcademia_ClienteAcademiaId",
                        column: x => x.ClienteAcademiaId,
                        principalTable: "ClientesAcademia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Checkin_Estabelecimentos_EstabelecimentoId",
                        column: x => x.EstabelecimentoId,
                        principalTable: "Estabelecimentos",
                        principalColumn: "EstabelecimentoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Checkin_ReservaAula_ReservaAulaId",
                        column: x => x.ReservaAulaId,
                        principalTable: "ReservaAula",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Checkin_TurmaAula_TurmaAulaId",
                        column: x => x.TurmaAulaId,
                        principalTable: "TurmaAula",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Agendamentos_ClienteAcademiaId",
                table: "Agendamentos",
                column: "ClienteAcademiaId");

            migrationBuilder.CreateIndex(
                name: "IX_Agendamentos_ClienteSistemaId",
                table: "Agendamentos",
                column: "ClienteSistemaId");

            migrationBuilder.CreateIndex(
                name: "IX_Agendamentos_StatusId",
                table: "Agendamentos",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Agendamentos_TipoServicoId",
                table: "Agendamentos",
                column: "TipoServicoId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_GenerosId",
                table: "AspNetUsers",
                column: "GenerosId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_TipoContaId",
                table: "AspNetUsers",
                column: "TipoContaId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Checkin_ClienteAcademiaId",
                table: "Checkin",
                column: "ClienteAcademiaId");

            migrationBuilder.CreateIndex(
                name: "IX_Checkin_EstabelecimentoId",
                table: "Checkin",
                column: "EstabelecimentoId");

            migrationBuilder.CreateIndex(
                name: "IX_Checkin_ReservaAulaId",
                table: "Checkin",
                column: "ReservaAulaId");

            migrationBuilder.CreateIndex(
                name: "IX_Checkin_TurmaAulaId",
                table: "Checkin",
                column: "TurmaAulaId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientesAcademia_ClientesSistemaId",
                table: "ClientesAcademia",
                column: "ClientesSistemaId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientesAcademia_EmpresaId",
                table: "ClientesAcademia",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientesAcademia_EstabelecimentoId",
                table: "ClientesAcademia",
                column: "EstabelecimentoId");

            migrationBuilder.CreateIndex(
                name: "IX_ClientesAcademia_UserId",
                table: "ClientesAcademia",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ClientesBlobs_TipoBlobsId",
                table: "ClientesBlobs",
                column: "TipoBlobsId");

            migrationBuilder.CreateIndex(
                name: "IX_ClienteSistemaFinanceiro_IdClienteSistema",
                table: "ClienteSistemaFinanceiro",
                column: "IdClienteSistema");

            migrationBuilder.CreateIndex(
                name: "IX_ClienteSistemaFinanceiro_IdTipoConta",
                table: "ClienteSistemaFinanceiro",
                column: "IdTipoConta");

            migrationBuilder.CreateIndex(
                name: "IX_ClienteSistemaUsuarios_IdClienteSistema",
                table: "ClienteSistemaUsuarios",
                column: "IdClienteSistema");

            migrationBuilder.CreateIndex(
                name: "IX_ClienteSistemaUsuarios_UserId",
                table: "ClienteSistemaUsuarios",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConfiguracaoFinanceiraEstabelecimento_EstabelecimentoId",
                table: "ConfiguracaoFinanceiraEstabelecimento",
                column: "EstabelecimentoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContaPagar_EstabelecimentoId_StatusContaPagar",
                table: "ContaPagar",
                columns: new[] { "EstabelecimentoId", "StatusContaPagar" });

            migrationBuilder.CreateIndex(
                name: "IX_ContaReceber_ClienteAcademiaId",
                table: "ContaReceber",
                column: "ClienteAcademiaId");

            migrationBuilder.CreateIndex(
                name: "IX_ContaReceber_EstabelecimentoId_DataCompetencia",
                table: "ContaReceber",
                columns: new[] { "EstabelecimentoId", "DataCompetencia" });

            migrationBuilder.CreateIndex(
                name: "IX_ContaReceber_EstabelecimentoId_StatusContaReceber",
                table: "ContaReceber",
                columns: new[] { "EstabelecimentoId", "StatusContaReceber" });

            migrationBuilder.CreateIndex(
                name: "IX_ContaReceber_PlanoAlunoId",
                table: "ContaReceber",
                column: "PlanoAlunoId");

            migrationBuilder.CreateIndex(
                name: "IX_ContaReceber_ReferenciaExterna_OrigemReceita",
                table: "ContaReceber",
                columns: new[] { "ReferenciaExterna", "OrigemReceita" });

            migrationBuilder.CreateIndex(
                name: "IX_Empresas_UserId",
                table: "Empresas",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Estabelecimentos_EmpresaId",
                table: "Estabelecimentos",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_Estabelecimentos_EnderecoEstabelecimentosId",
                table: "Estabelecimentos",
                column: "EnderecoEstabelecimentosId");

            migrationBuilder.CreateIndex(
                name: "IX_Funcionarios_CargoId",
                table: "Funcionarios",
                column: "CargoId");

            migrationBuilder.CreateIndex(
                name: "IX_Funcionarios_EmpresaId",
                table: "Funcionarios",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_Funcionarios_EstabelecimentoId",
                table: "Funcionarios",
                column: "EstabelecimentoId");

            migrationBuilder.CreateIndex(
                name: "IX_Funcionarios_UserId",
                table: "Funcionarios",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FuncionarioServicos_FuncionarioId",
                table: "FuncionarioServicos",
                column: "FuncionarioId");

            migrationBuilder.CreateIndex(
                name: "IX_FuncionarioServicos_ServicoId",
                table: "FuncionarioServicos",
                column: "ServicoId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeHorario_EstabelecimentoId",
                table: "GradeHorario",
                column: "EstabelecimentoId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeHorario_FuncionarioId",
                table: "GradeHorario",
                column: "FuncionarioId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeHorario_ModalidadeId",
                table: "GradeHorario",
                column: "ModalidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeHorarioDiaSemana_GradeHorarioId",
                table: "GradeHorarioDiaSemana",
                column: "GradeHorarioId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeHorarioItem_EstabelecimentoId",
                table: "GradeHorarioItem",
                column: "EstabelecimentoId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeHorarioItem_FuncionarioId",
                table: "GradeHorarioItem",
                column: "FuncionarioId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeHorarioItem_ModalidadeId",
                table: "GradeHorarioItem",
                column: "ModalidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoricoPlanoAluno_PlanoAlunoId",
                table: "HistoricoPlanoAluno",
                column: "PlanoAlunoId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimentoCaixa_ContaPagarId",
                table: "MovimentoCaixa",
                column: "ContaPagarId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimentoCaixa_ContaReceberId",
                table: "MovimentoCaixa",
                column: "ContaReceberId");

            migrationBuilder.CreateIndex(
                name: "IX_MovimentoCaixa_EstabelecimentoId_DataMovimento",
                table: "MovimentoCaixa",
                columns: new[] { "EstabelecimentoId", "DataMovimento" });

            migrationBuilder.CreateIndex(
                name: "IX_MovimentoCaixa_RecebimentoId",
                table: "MovimentoCaixa",
                column: "RecebimentoId");

            migrationBuilder.CreateIndex(
                name: "IX_PartnerCheckinMapping_CheckinId_Provider",
                table: "PartnerCheckinMapping",
                columns: new[] { "CheckinId", "Provider" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartnerCheckinMapping_ExternalCheckinId_Provider",
                table: "PartnerCheckinMapping",
                columns: new[] { "ExternalCheckinId", "Provider" });

            migrationBuilder.CreateIndex(
                name: "IX_PartnerClassMapping_ExternalOccurrenceId_Provider",
                table: "PartnerClassMapping",
                columns: new[] { "ExternalOccurrenceId", "Provider" });

            migrationBuilder.CreateIndex(
                name: "IX_PartnerClassMapping_TurmaAulaId_Provider",
                table: "PartnerClassMapping",
                columns: new[] { "TurmaAulaId", "Provider" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartnerIntegrationConfig_EstabelecimentoId_Provider",
                table: "PartnerIntegrationConfig",
                columns: new[] { "EstabelecimentoId", "Provider" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartnerMemberMapping_ClienteAcademiaId_Provider",
                table: "PartnerMemberMapping",
                columns: new[] { "ClienteAcademiaId", "Provider" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartnerMemberMapping_ExternalMemberId_Provider",
                table: "PartnerMemberMapping",
                columns: new[] { "ExternalMemberId", "Provider" },
                unique: true,
                filter: "[ExternalMemberId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PartnerReservationMapping_ExternalReservationId_Provider",
                table: "PartnerReservationMapping",
                columns: new[] { "ExternalReservationId", "Provider" });

            migrationBuilder.CreateIndex(
                name: "IX_PartnerReservationMapping_ReservaAulaId_Provider",
                table: "PartnerReservationMapping",
                columns: new[] { "ReservaAulaId", "Provider" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartnerWebhookLog_ConfigId_CreatedAt",
                table: "PartnerWebhookLog",
                columns: new[] { "ConfigId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_PartnerWebhookLog_EstabelecimentoId_Provider_CreatedAt",
                table: "PartnerWebhookLog",
                columns: new[] { "EstabelecimentoId", "Provider", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_PartnerWebhookLog_IdempotencyKey_Provider",
                table: "PartnerWebhookLog",
                columns: new[] { "IdempotencyKey", "Provider" },
                unique: true,
                filter: "[IdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PlanoAluno_AlunoAcademiaId",
                table: "PlanoAluno",
                column: "AlunoAcademiaId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanoAluno_PlanoId",
                table: "PlanoAluno",
                column: "PlanoId");

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_BlobId",
                table: "Profiles",
                column: "BlobId");

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_EnderecoId",
                table: "Profiles",
                column: "EnderecoId");

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_GenerosId",
                table: "Profiles",
                column: "GenerosId");

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_RoleId",
                table: "Profiles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Profiles_UserId",
                table: "Profiles",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Recebimento_ContaReceberId_DataRecebimento",
                table: "Recebimento",
                columns: new[] { "ContaReceberId", "DataRecebimento" });

            migrationBuilder.CreateIndex(
                name: "IX_ReservaAula_ClienteAcademiaId",
                table: "ReservaAula",
                column: "ClienteAcademiaId");

            migrationBuilder.CreateIndex(
                name: "IX_ReservaAula_TurmaAulaId",
                table: "ReservaAula",
                column: "TurmaAulaId");

            migrationBuilder.CreateIndex(
                name: "IX_ServicosEstalecimentos_EstalecimentId",
                table: "ServicosEstalecimentos",
                column: "EstalecimentId");

            migrationBuilder.CreateIndex(
                name: "IX_TipoUsuario_IdTipoUsuarioContrato",
                table: "TipoUsuario",
                column: "IdTipoUsuarioContrato");

            migrationBuilder.CreateIndex(
                name: "IX_TipoUsuario_UserId",
                table: "TipoUsuario",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TurmaAula_EstabelecimentoId",
                table: "TurmaAula",
                column: "EstabelecimentoId");

            migrationBuilder.CreateIndex(
                name: "IX_TurmaAula_FuncionarioId",
                table: "TurmaAula",
                column: "FuncionarioId");

            migrationBuilder.CreateIndex(
                name: "IX_TurmaAula_GradeHorarioId",
                table: "TurmaAula",
                column: "GradeHorarioId");

            migrationBuilder.CreateIndex(
                name: "IX_TurmaAula_ModalidadeId",
                table: "TurmaAula",
                column: "ModalidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioEstabelecimento_CargoId",
                table: "UsuarioEstabelecimento",
                column: "CargoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioEstabelecimento_EstabelecimentoId",
                table: "UsuarioEstabelecimento",
                column: "EstabelecimentoId");

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioEstabelecimento_UsuarioId",
                table: "UsuarioEstabelecimento",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Agendamentos");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Checkin");

            migrationBuilder.DropTable(
                name: "ClienteSistemaFinanceiro");

            migrationBuilder.DropTable(
                name: "ClienteSistemaResultadoDashboards");

            migrationBuilder.DropTable(
                name: "ClienteSistemaUsuarios");

            migrationBuilder.DropTable(
                name: "ClientesSistemasResultados");

            migrationBuilder.DropTable(
                name: "ConfiguracaoFinanceiraEstabelecimento");

            migrationBuilder.DropTable(
                name: "FuncionarioServicos");

            migrationBuilder.DropTable(
                name: "GradeHorarioDiaSemana");

            migrationBuilder.DropTable(
                name: "GradeHorarioItem");

            migrationBuilder.DropTable(
                name: "HistoricoPlanoAluno");

            migrationBuilder.DropTable(
                name: "LogsError");

            migrationBuilder.DropTable(
                name: "MovimentoCaixa");

            migrationBuilder.DropTable(
                name: "PartnerCheckinMapping");

            migrationBuilder.DropTable(
                name: "PartnerClassMapping");

            migrationBuilder.DropTable(
                name: "PartnerIntegrationConfig");

            migrationBuilder.DropTable(
                name: "PartnerMemberMapping");

            migrationBuilder.DropTable(
                name: "PartnerReservationMapping");

            migrationBuilder.DropTable(
                name: "PartnerWebhookLog");

            migrationBuilder.DropTable(
                name: "Profiles");

            migrationBuilder.DropTable(
                name: "ProfilesResultados");

            migrationBuilder.DropTable(
                name: "ServicosEstalecimentos");

            migrationBuilder.DropTable(
                name: "TipoUsuario");

            migrationBuilder.DropTable(
                name: "UsuarioEstabelecimento");

            migrationBuilder.DropTable(
                name: "StatusAgendamento");

            migrationBuilder.DropTable(
                name: "TipoServicos");

            migrationBuilder.DropTable(
                name: "ReservaAula");

            migrationBuilder.DropTable(
                name: "ServicosPc");

            migrationBuilder.DropTable(
                name: "ContaPagar");

            migrationBuilder.DropTable(
                name: "Recebimento");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "ClientesBlobs");

            migrationBuilder.DropTable(
                name: "ClientesEnderecos");

            migrationBuilder.DropTable(
                name: "TipoUsuarioContrato");

            migrationBuilder.DropTable(
                name: "UsuarioEstabelecimentoCargosLst");

            migrationBuilder.DropTable(
                name: "TurmaAula");

            migrationBuilder.DropTable(
                name: "ContaReceber");

            migrationBuilder.DropTable(
                name: "TipoBlobs");

            migrationBuilder.DropTable(
                name: "GradeHorario");

            migrationBuilder.DropTable(
                name: "PlanoAluno");

            migrationBuilder.DropTable(
                name: "Funcionarios");

            migrationBuilder.DropTable(
                name: "Modalidades");

            migrationBuilder.DropTable(
                name: "ClientesAcademia");

            migrationBuilder.DropTable(
                name: "PlanosAcademia");

            migrationBuilder.DropTable(
                name: "Cargos");

            migrationBuilder.DropTable(
                name: "ClientesSistema");

            migrationBuilder.DropTable(
                name: "Estabelecimentos");

            migrationBuilder.DropTable(
                name: "Empresas");

            migrationBuilder.DropTable(
                name: "EnderecoEstabelecimentos");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Generos");

            migrationBuilder.DropTable(
                name: "TipoConta");
        }
    }
}

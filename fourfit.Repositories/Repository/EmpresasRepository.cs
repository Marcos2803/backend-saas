
using fourfit.Domain.Entities;
using fourfit.Domain.Intefaces;
using fourfit.Infra.Data.Contexto;
using fourfit.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;


namespace fourfit.Repositories.Repository
{
    public class EmpresasRepository : BaseRepository<Empresas>, IEmpresasRepository
    {
        private readonly DataContexto _dataContexto;

        public EmpresasRepository(DataContexto dataContexto) : base(dataContexto)
        {
            _dataContexto = dataContexto;
        }

        public async Task<Empresas?> BuscarEmpresa(string? razaoSocial, string? proprietarioNome)
        {
            IQueryable<Empresas> query = _dataContexto.Set<Empresas>();

            if (!string.IsNullOrWhiteSpace(razaoSocial))
                query = query.Where(x => x.RazaoSocial.Contains(razaoSocial));

            if (!string.IsNullOrWhiteSpace(proprietarioNome))
                query = query.Where(x => x.ProprietarioNome.Contains(proprietarioNome));

           
            return await query.FirstOrDefaultAsync();

        }
 
        public async Task<Empresas> BuscarEmpresaPorRegiao(string cidade, string regiao)
        {
            throw new NotImplementedException();
        }

        public async Task<Empresas?> BuscarEmpresaAtivaAsync(int empresaId, int? activeEstabelecimentoId, CancellationToken cancellationToken = default)
        {
            return await _dataContexto.Set<Empresas>()
                .AsNoTracking()
                .Where(e => e.EmpresaId == empresaId && e.Ativo == true)
                .Select(e => new Empresas
                {
                    EmpresaId = e.EmpresaId,
                    RazaoSocial = e.RazaoSocial,
                    ProprietarioNome = e.ProprietarioNome,
                    CNPJ = e.CNPJ,
                    Telefone = e.Telefone,
                    Email = e.Email,
                    Ativo = e.Ativo,
                    DataCriacao = e.DataCriacao,
                    DataAt = e.DataAt,
                    Logo = e.Logo,
                    Estabelecimentos = e.Estabelecimentos!
                        .Where(est => est.Ativo)
                        .Select(est => new Estabelecimentos
                        {
                            EstabelecimentoId = est.EstabelecimentoId,
                            NomeFantasia = est.NomeFantasia,
                            RazaoSocial = est.RazaoSocial,
                            CNPJ = est.CNPJ,
                            Telefone = est.Telefone,
                            Email = est.Email,
                            Ativo = est.Ativo,
                            EmpresaId = est.EmpresaId,
                            EnderecoEstabelecimentosId = est.EnderecoEstabelecimentosId,
                            EnderecoEstabelecimentos = est.EnderecoEstabelecimentos == null
                                ? null
                                : new EnderecoEstabelecimentos
                                {
                                    Id = est.EnderecoEstabelecimentos.Id,
                                    Cep = est.EnderecoEstabelecimentos.Cep,
                                    Rua = est.EnderecoEstabelecimentos.Rua,
                                    Numero = est.EnderecoEstabelecimentos.Numero,
                                    Bairro = est.EnderecoEstabelecimentos.Bairro,
                                    Cidade = est.EnderecoEstabelecimentos.Cidade,
                                    Estado = est.EnderecoEstabelecimentos.Estado
                                }
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<IEnumerable<Empresas>> BuscarEmpresaVisitantes(string? razaoSocial, string? proprietarioNome)
        {
            
            return await _dataContexto.Set<Empresas>()
                    .Where(e =>  e.Ativo == true)
                    .Select(e => new Empresas
                    {
                        Logo = e.Logo,
                        EmpresaId = e.EmpresaId,
                        RazaoSocial = e.RazaoSocial,
                        ProprietarioNome = e.ProprietarioNome,
                        CNPJ = e.CNPJ,
                        Telefone = e.Telefone,
                        Email = e.Email,
                        Ativo = e.Ativo,
                        DataCriacao = e.DataCriacao,
                        
                        Estabelecimentos = e.Estabelecimentos!
                            .Where(est => est.Ativo == true)
                            .Select(est => new Estabelecimentos
                            {
                                EstabelecimentoId = est.EstabelecimentoId,
                                NomeFantasia = est.NomeFantasia,
                                RazaoSocial = est.RazaoSocial,
                                CNPJ = est.CNPJ,
                                Telefone = est.Telefone,
                                Email = est.Email,
                                Ativo = est.Ativo,
                                EnderecoEstabelecimentos = new EnderecoEstabelecimentos
                                {
                                    Id = est.EnderecoEstabelecimentos!.Id,
                                    Cidade = est.EnderecoEstabelecimentos.Cidade,
                                    Estado = est.EnderecoEstabelecimentos.Estado,
                                    Bairro = est.EnderecoEstabelecimentos.Bairro,
                                    Rua = est.EnderecoEstabelecimentos.Rua,
                                    Numero = est.EnderecoEstabelecimentos.Numero,
                                    Cep = est.EnderecoEstabelecimentos.Cep
                                }
                            })
                            .ToList()
                    })
                    .ToListAsync();



        }

        public async Task<Empresas?> BuscarEmpresa_Estabelecimentos(string UserId, bool isAtivoEmpresa, bool isAtivoEstabelecimento)
        {
            return await _dataContexto.Set<Empresas>()
                     .Where(e => e.UserId == UserId && e.Ativo == isAtivoEmpresa)
                     .Select(e => new Empresas
                     {
                         EmpresaId = e.EmpresaId,
                         RazaoSocial = e.RazaoSocial,
                         ProprietarioNome = e.ProprietarioNome,
                         CNPJ = e.CNPJ,
                         Telefone = e.Telefone,
                         Email = e.Email,
                         Ativo = e.Ativo,
                         DataCriacao = e.DataCriacao,
                         Logo = e.Logo,
                         Estabelecimentos = e.Estabelecimentos
                             .Where(est => est.Ativo == isAtivoEstabelecimento)
                             .Select(est => new Estabelecimentos
                             {
                                 EstabelecimentoId = est.EstabelecimentoId,
                                 NomeFantasia = est.NomeFantasia,
                                 RazaoSocial = est.RazaoSocial,
                                 CNPJ = est.CNPJ,
                                 Telefone = est.Telefone,
                                 Email = est.Email,
                                 Ativo = est.Ativo
                             })
                             .ToList()
                     })
                     .FirstOrDefaultAsync();
        }

        public async Task<Empresas> BuscarPorUser(string UserId)
        {

            return await _dataContexto.Set<Empresas>()
                         .FirstOrDefaultAsync(e => e.UserId == UserId);
        }

        async Task<int> IEmpresasRepository.Cadastrar(Empresas empresa)
        {
            await _dataContexto.Set<Empresas>().AddAsync(empresa);
            var returnoId = typeof(Empresas).GetProperty(nameof(empresa.EmpresaId));
            await _dataContexto.SaveChangesAsync();
            if (returnoId == null)
                throw new InvalidOperationException("Tabela Empresas não possui um propriedade EmpresaId");

            return (int)returnoId.GetValue(empresa);

        }
    }
}

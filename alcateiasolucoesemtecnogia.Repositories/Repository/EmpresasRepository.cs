using alcateiasolucoesemtecnoliga.Infra.Data.Contexto;
using alcateiasolucoesemtecnologia.Domain.Entities;
using alcateiasolucoesemtecnologia.Domain.Intefaces;
using alcateiasolucoesemtecnologia.Repositories.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace alcateiasolucoesemtecnologia.Repositories.Repository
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

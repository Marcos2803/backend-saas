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

        public async Task<Empresas> BuscarPorUser(string UserId)
        {
            return await _dataContexto.Set<Empresas>().FirstOrDefaultAsync(x => x.UserId == UserId);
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


namespace alcateiasolucoesemtecnologia.WebApi.Barbearia.ViewModels.Funcionarios
{
    public class FuncionarioServicosViewModel
    {
        public int Id { get; set; }
        public decimal Preco { get; set; }
        public TimeSpan Duracao { get; set; }
        public int FuncionarioId { get; set; }
        public int ServicoId { get; set; }
        
    }
}

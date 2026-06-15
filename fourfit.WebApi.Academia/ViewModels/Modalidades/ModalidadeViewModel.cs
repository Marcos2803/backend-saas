namespace fourfit.WebApi.Academia.ViewModels.Modalidades
{
    public class ModalidadeViewModel
    {
        public long Id { get; set; }
        public string? Descricao { get; set; }
        public bool PermiteCheckin { get; set; }
        public string? Status { get; set; }
    }
}

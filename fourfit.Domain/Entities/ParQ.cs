
namespace fourfit.Domain.Entities
{
    public class ParQ
    {
        public long Id { get; set; }
        public long AlunoAcademiaId { get; set; }
        public ClientesAcademia AlunoAcademia { get; set; }
        public bool ProblemaCardioco { get; set; }
        public bool DorNoPeitoNoExecicioFisico { get; set; }
        public bool DesmaioTontura { get; set; }
        public bool TomaMedicamentoPressao { get; set; }
    }
}

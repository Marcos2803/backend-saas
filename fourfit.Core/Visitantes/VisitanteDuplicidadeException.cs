using fourfit.Core.Visitantes.Contracts;

namespace fourfit.Core.Visitantes
{
    public sealed class VisitanteDuplicidadeException : InvalidOperationException
    {
        public VisitanteDuplicidadeException(VisitanteDuplicidadeResultadoDto resultado)
            : base("Ja existe cadastro potencialmente duplicado para este visitante.")
        {
            Resultado = resultado;
        }

        public VisitanteDuplicidadeResultadoDto Resultado { get; }
    }
}

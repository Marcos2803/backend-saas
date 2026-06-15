using fourfit.Core.TurmasAula.Contracts;

namespace fourfit.Core.TurmasAula.Exceptions
{
    public sealed class OperacaoElegibilidadeException : InvalidOperationException
    {
        public OperacaoElegibilidadeException(
            int httpStatusCode,
            string? code,
            string message,
            IReadOnlyCollection<AlunoMotivoBloqueioDto> motivos)
            : base(message)
        {
            HttpStatusCode = httpStatusCode;
            Code = code;
            Motivos = motivos;
        }

        public int HttpStatusCode { get; }
        public string? Code { get; }
        public IReadOnlyCollection<AlunoMotivoBloqueioDto> Motivos { get; }
    }
}

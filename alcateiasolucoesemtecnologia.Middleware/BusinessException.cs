namespace alcateiasolucoesemtecnologia.Middleware
{
    public class BusinessException:Exception
    {
        public int StatusCode { get; }

        protected BusinessException(string message, int statusCode = 400) : base(message)
        {
            StatusCode = statusCode;
        }
    }

    public class RegistroDuplicadoException : BusinessException
    {
        public RegistroDuplicadoException(string mensagem)
            : base(mensagem, 409) // Conflict
        { }
    }

    public class RegraDeNegocioException : BusinessException
    {
        public RegraDeNegocioException(string mensagem)
            : base(mensagem, 400) // Bad Request
        { }
    }
}

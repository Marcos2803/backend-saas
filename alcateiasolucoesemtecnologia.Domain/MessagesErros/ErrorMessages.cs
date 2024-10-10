namespace alcateiasolucoesemtecnologia.Domain.MessagesErros
{
    public static class ErrorMessages
    {
        public const string RequiredField = "O campo {0} é obrigatório.";
        public const string InvalidField = "O campo {0} é inválido.";
        public const string NotFound = "O recurso solicitado não foi encontrado.";
        public const string UnauthorizedAccess = "Acesso não autorizado.";
        public const string OperationFailed = "A operação falhou, tente novamente mais tarde.";
        public const string UnexpectedError = "Ocorreu um erro inesperado. Tente novamente.";

        // Mensagens de validação específicas
        public const string InvalidEmail = "O e-mail fornecido é inválido.";
        public const string InvalidPassword = "A senha deve ter no mínimo {0} caracteres e conter letras e números.";

        // Mensagens personalizadas
        public static string CustomMessage(string message)
        {
            return $"Erro: {message}";
        }

        // Mensagem com suporte a placeholders (formatação)
        public static string FormatMessage(string message, params object[] args)
        {
            return string.Format(message, args);
        }
    }
}

using fourfit.Core.Auth.Contracts;

namespace fourfit.Core.Auth.Exceptions
{
    public sealed class AuthException : Exception
    {
        public AuthException(string code, string message) : base(message)
        {
            Code = code;
        }

        public string Code { get; }

        public AuthErrorResponseDto ToResponse()
        {
            return new AuthErrorResponseDto
            {
                Code = Code,
                Message = Message
            };
        }
    }
}

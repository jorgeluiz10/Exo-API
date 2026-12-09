namespace ExoApi.Exceptions;

public abstract class AppException(int statusCode, string mensagem) : Exception(mensagem)
{
    public int StatusCode { get; } = statusCode;
}

public class NotFoundException(string mensagem) : AppException(StatusCodes.Status404NotFound, mensagem);

public class ConflictException(string mensagem) : AppException(StatusCodes.Status409Conflict, mensagem);

public class RegraNegocioException(string mensagem) : AppException(StatusCodes.Status400BadRequest, mensagem);

public class CredenciaisInvalidasException() : AppException(StatusCodes.Status401Unauthorized, "E-mail ou senha inválidos.");

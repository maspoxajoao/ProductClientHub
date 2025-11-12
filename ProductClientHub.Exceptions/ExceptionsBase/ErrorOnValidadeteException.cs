using System.Net;

namespace ProductClientHub.Exceptions.ExceptionsBase;
public class ErrorOnValidadeteException : ProductClientHubException
{
    private readonly List<string> _errors;
    public ErrorOnValidadeteException(List<string> errorMenssages) : base(string.Empty)
    {
        _errors = errorMenssages;
    }

    public override List<string> GetErrors() => _errors;

    public override HttpStatusCode GetHttpStatusCode() => HttpStatusCode.BadRequest;
}


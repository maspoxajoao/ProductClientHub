using System.Net;

namespace ProductClientHub.Exceptions.ExceptionsBase;
public abstract class ProductClientHubException : SystemException
{
    public ProductClientHubException(string errorMenssage) : base(errorMenssage)
    {
    }

    public abstract List<string> GetErrors();
    public abstract HttpStatusCode GetHttpStatusCode();
}


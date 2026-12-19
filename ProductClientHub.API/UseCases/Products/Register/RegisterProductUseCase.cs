using ProductClientHub.API.Entities;
using ProductClientHub.API.Infrastructure;
using ProductClientHub.API.UseCases.Products.SharedValidator;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Products.Register;

public class RegisterProductUseCase
{
    private readonly ProductClientHubDbContext _dbContext;

    public RegisterProductUseCase(ProductClientHubDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public ResponseShortProductJson Execute(Guid clientId, RequestProductJson request)
    {
        Validate(clientId, request);

        var entity = new Product
        {
            Name = request.Name,
            Brand = request.Brand,
            Price = request.Price,
            ClientId = clientId,
        };

        _dbContext.Products.Add(entity);
        _dbContext.SaveChanges();

        return new ResponseShortProductJson
        {
            Id = entity.Id,
            Name = entity.Name,
        };
    }

    private void Validate(Guid clientId, RequestProductJson request)
    {
        var clientExists = _dbContext.Clients.Any(client => client.Id == clientId);
        if (clientExists == false)
        {
            throw new NotFoundException("Cliente não existe");
        }

        var validator = new RequestProductValidator();
        var result = validator.Validate(request);

        if (result.IsValid == false)
        {
            var errors = result.Errors.Select(e => e.ErrorMessage).ToList();
            throw new ErrorOnValidadeteException(errors);
        }
    }
}

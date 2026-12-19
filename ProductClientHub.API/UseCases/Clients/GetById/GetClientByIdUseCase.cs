using Microsoft.EntityFrameworkCore;
using ProductClientHub.API.Infrastructure;
using ProductClientHub.Communication.Responses;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Clients.GetById;

public class GetClientByIdUseCase
{
    private readonly ProductClientHubDbContext _dbContext;

    public GetClientByIdUseCase(ProductClientHubDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public ResponseClientJson Execute(Guid id)
    {
        var entity = _dbContext.Clients
            .AsNoTracking()
            .Include(c => c.Products)
            .FirstOrDefault(c => c.Id == id);

        if (entity is null)
        {
            throw new NotFoundException("Cliente não encontrado.");
        }

        return new ResponseClientJson
        {
            Id = entity.Id,
            Name = entity.Name,
            Email = entity.Email,
            Products = entity.Products.Select(p => new ResponseShortProductJson
            {
                Id = p.Id,
                Name = p.Name,
            }).ToList()
        };
    }
}

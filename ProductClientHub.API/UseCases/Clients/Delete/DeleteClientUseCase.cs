using ProductClientHub.API.Infrastructure;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Clients.Delete;

public class DeleteClientUseCase
{
    private readonly ProductClientHubDbContext _dbContext;

    public DeleteClientUseCase(ProductClientHubDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Execute(Guid id)
    {
        var entity = _dbContext.Clients.FirstOrDefault(c => c.Id == id);
        if (entity is null)
        {
            throw new NotFoundException("Cliente não encontrado.");
        }

        _dbContext.Clients.Remove(entity);
        _dbContext.SaveChanges();
    }
}

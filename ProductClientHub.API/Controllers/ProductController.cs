using Microsoft.AspNetCore.Mvc;
using ProductClientHub.API.UseCases.Products.Delete;
using ProductClientHub.API.UseCases.Products.Register;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;

namespace ProductClientHub.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    [HttpPost]
    [Route("{clientId}")]
    [ProducesResponseType(typeof(ResponseShortProductJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ReponseErrorMessagesJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ReponseErrorMessagesJson), StatusCodes.Status404NotFound)]
    public IActionResult Register(
        [FromServices] RegisterProductUseCase useCase,
        [FromRoute] Guid clientId,
        [FromBody] RequestProductJson request)
    {
        var response = useCase.Execute(clientId, request);

        return Created(string.Empty, response);
    }

    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ReponseErrorMessagesJson), StatusCodes.Status404NotFound)]
    public IActionResult Delete(
        [FromServices] DeleteProductUseCase useCase,
        [FromRoute] Guid id)
    {
        useCase.Execute(id);

        return NoContent();
    }
}

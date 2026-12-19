using Microsoft.AspNetCore.Mvc;
using ProductClientHub.API.UseCases.Clients.Delete;
using ProductClientHub.API.UseCases.Clients.GetAll;
using ProductClientHub.API.UseCases.Clients.GetById;
using ProductClientHub.API.UseCases.Clients.Register;
using ProductClientHub.API.UseCases.Clients.Update;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;

namespace ProductClientHub.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClientsController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseShortClientJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ReponseErrorMessagesJson), StatusCodes.Status400BadRequest)]
    public IActionResult Register(
        [FromServices] RegisterClientUseCase useCase,
        [FromBody] RequestClientJson request)
    {
        var response = useCase.Execute(request);

        return Created(string.Empty, response);
    }

    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ReponseErrorMessagesJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ReponseErrorMessagesJson), StatusCodes.Status404NotFound)]
    public IActionResult Update(
        [FromServices] UpdateClientUseCase useCase,
        [FromRoute] Guid id,
        [FromBody] RequestClientJson request)
    {
        useCase.Execute(id, request);

        return NoContent();
    }

    [HttpGet]
    [ProducesResponseType(typeof(ResponseAllClientsJson), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult GetAll([FromServices] GetAllClientsUseCase useCase)
    {
        var response = useCase.Execute();

        if (response.Clients.Count == 0)
        {
            return NoContent();
        }

        return Ok(response);
    }

    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(ResponseClientJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ReponseErrorMessagesJson), StatusCodes.Status404NotFound)]
    public IActionResult GetById(
        [FromServices] GetClientByIdUseCase useCase,
        [FromRoute] Guid id)
    {
        var response = useCase.Execute(id);

        return Ok(response);
    }

    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ReponseErrorMessagesJson), StatusCodes.Status404NotFound)]
    public IActionResult Delete(
        [FromServices] DeleteClientUseCase useCase,
        [FromRoute] Guid id)
    {
        useCase.Execute(id);

        return NoContent();
    }
}

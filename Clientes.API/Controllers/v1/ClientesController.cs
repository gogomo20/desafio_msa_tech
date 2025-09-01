using MediatR;
using Microsoft.AspNetCore.Mvc;
using NHibernate.Engine;
using Clientes.Aplication.Responses;
using Clientes.Aplication.UseCases.Clientes.Commands.Create;
using Clientes.Aplication.UseCases.Clientes.Commands.Delete;
using Clientes.Aplication.UseCases.Clientes.Commands.Update;
using Clientes.Aplication.UseCases.Clientes.Queries.Get;
using Clientes.Aplication.UseCases.Clientes.Queries.List;
using Clientes.Aplication.UseCases.Clientes.Responses;

namespace Clientes.Controllers.v1;

[ApiController]
[Route(("api/v1/[controller]"))]
public class ClientesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClientesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(GenericResponse<long>))]
    public async Task<IActionResult> CreateAsync([FromBody] CreateClienteCommand command,
        CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(command, cancellationToken);
        return response.Success
            ? new ObjectResult(response) { StatusCode = StatusCodes.Status201Created }
            : BadRequest(response);
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GenericResponse<long>))]
    public async Task<IActionResult> UpdateAsync([FromRoute] long id, [FromBody] UpdateClienteCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;
        var response = await _mediator.Send(command, cancellationToken);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status202Accepted, Type = typeof(GenericResponseNoData))]
    public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
    {
        var command = new DeleteClienteCommand { Id = id };
        var response = await _mediator.Send(command, cancellationToken);
        return response.Success ? Accepted(response) : BadRequest(response);
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GenericResponse<ClienteResponse>))]
    public async Task<IActionResult> GetByIdAsync([FromRoute] long id, CancellationToken cancellationToken)
    {
        var query = new GetClienteQuery() { Id = id };
        var response = await _mediator.Send(query, cancellationToken);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DefaultApiResponse<ICollection<ClienteResponse>>))]
    public async Task<IActionResult> ListAsync([FromQuery] ListClienteQuery query, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(query, cancellationToken);
        return Ok(response);
    }
    
}
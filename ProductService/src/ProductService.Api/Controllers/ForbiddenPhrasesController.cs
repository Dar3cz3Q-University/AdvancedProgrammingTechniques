using ProductService.Application.ForbiddenPhrases.Command.AddForbiddenPhrase;
using ProductService.Application.ForbiddenPhrases.Command.DeleteForbiddenPhrase;
using ProductService.Application.ForbiddenPhrases.Query.GetForbiddenPhrase;
using ProductService.Application.ForbiddenPhrases.Query.ListForbiddenPhrases;
using ProductService.Contracts.ForbiddenPhrases.Request;
using ProductService.Contracts.ForbiddenPhrases.Response;
using Asp.Versioning;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Api.Controllers;

namespace ProductService.Api.Controllers;

[ApiVersion(1)]
[Route("api/v{version:apiVersion}/forbidden-phrases")]
public sealed class ForbiddenPhrasesController(ISender sender, IMapper mapper) : ApiController
{
    [HttpGet]
    [ProducesResponseType<List<ForbiddenPhraseResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var phrases = await sender.Send(new ListForbiddenPhrasesQuery(), cancellationToken);

        return Ok(mapper.Map<List<ForbiddenPhraseResponse>>(phrases));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<ForbiddenPhraseResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var phrase = await sender.Send(new GetForbiddenPhraseQuery(id), cancellationToken);

        return phrase.Match(value => Ok(mapper.Map<ForbiddenPhraseResponse>(value)), Problem);
    }

    [HttpPost]
    [ProducesResponseType<ForbiddenPhraseResponse>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Add(ForbiddenPhraseRequest request, CancellationToken cancellationToken)
    {
        var command = mapper.Map<AddForbiddenPhraseCommand>(request);
        var phrase = await sender.Send(command, cancellationToken);

        return phrase.Match(
            value => CreatedAtAction(nameof(GetById), new { id = value.Id.Value }, mapper.Map<ForbiddenPhraseResponse>(value)),
            Problem);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteForbiddenPhraseCommand(id), cancellationToken);

        return result.Match(_ => NoContent(), Problem);
    }
}

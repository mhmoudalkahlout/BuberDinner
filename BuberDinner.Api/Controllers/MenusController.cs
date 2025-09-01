using BuberDinner.Application.Menus.Commands.CreateMenu;
using BuberDinner.Contracts.Menus;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BuberDinner.Api.Controllers;

[Route("hosts/{hostId}/menus")]
public class MenusController : ApiController
{
    private readonly ISender _mediator;

    public MenusController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateMenu(CreateMenuRequest request, Guid hostId)
    {
        var sectionCommands = request.Sections
            .Select(section => new MenuSectionCommand(
                section.Name,
                section.Description,
                section.Items.Select(item => new MenuItemCommand(
                    item.Name,
                    item.Description)).ToList()
            )).ToList();

        var command = new CreateMenuCommand(
            hostId,
            request.Name,
            request.Description,
            sectionCommands);

        var createMenuResult = await _mediator.Send(command);
        return createMenuResult.Match(
            menu => Ok(new MenuResponse(
                menu.Id.Value.ToString(),
                menu.Name,
                menu.Description,
                menu.AverageRating != null ? (float?)menu.AverageRating.Value : null,
                menu.Sections.Select(section => new MenuSectionResponse(
                    section.Id.Value.ToString(),
                    section.Name,
                    section.Description,
                    section.Items.Select(item => new MenuItemResponse(
                        item.Id.Value.ToString(),
                        item.Name,
                        item.Description
                    )).ToList()
                )).ToList(),
                menu.HostId.Value.ToString(),
                menu.DinnerIds.Select(dinnerId => dinnerId.Value.ToString()).ToList(),
                menu.MenuReviewIds.Select(reviewId => reviewId.Value.ToString()).ToList(),
                menu.CreatedDateTime,
                menu.UpdatedDateTime
            )),
            errors => Problem(errors));
    }
}
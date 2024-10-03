using Microsoft.AspNetCore.Mvc;
using ShadowDark.Core;
using ShadowDark.Core.Domain.Models.Creatures;

namespace ShadowDark.Api.Controllers;

[ApiController]
[Route("api")]
public class BestiaryController : ControllerBase
{
    [HttpGet("mounts")]
    public async Task<IActionResult> GetMounts(
        [FromServices] IDataProvider<Mount> mountProvider,
        [FromQuery] int take = 10,
        [FromQuery] int skip = 0,
        [FromQuery] string keyword = "")
    {
        var mounts = await mountProvider.GetAsync(
            skip,
            take,
            w => w.Name.Contains(keyword),
            HttpContext.RequestAborted);

        return Ok(mounts);
    }

    [HttpGet("monsters")]
    public async Task<IActionResult> GetMonsters(
        [FromServices] IDataProvider<Monster> monsterProvider,
        [FromQuery] int take = 10,
        [FromQuery] int skip = 0,
        [FromQuery] string keyword = "")
    {
        var monster = await monsterProvider.GetAsync(
            skip,
            take,
            w => w.Name.Contains(keyword),
            HttpContext.RequestAborted);

        return Ok(monster);
    }
}

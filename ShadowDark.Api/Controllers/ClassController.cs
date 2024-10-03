using Microsoft.AspNetCore.Mvc;
using ShadowDark.Core;
using ShadowDark.Core.Domain.Models;

namespace ShadowDark.Api.Controllers;

[ApiController]
[Route("api/classes")]
public class ClassController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetClasses(
        [FromServices] IDataProvider<Class> classProvider,
        [FromQuery] int take = 10,
        [FromQuery] int skip = 0,
        [FromQuery] string keyword = "")
    {
        var @class = await classProvider.GetAsync(
            skip,
            take,
            w => w.Name.Contains(keyword),
            HttpContext.RequestAborted);

        return Ok(@class);
    }

    [HttpGet("titles")]
    public async Task<IActionResult> GetTitles(
        [FromServices] IDataProvider<Title> classProvider,
        [FromQuery] string keyword = "")
    {
        var titles = await classProvider.GetAsync(0, 1000, x => x.ClassName.Contains(keyword), HttpContext.RequestAborted);

        return Ok(titles);
    }
}

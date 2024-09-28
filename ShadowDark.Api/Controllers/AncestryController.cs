using Microsoft.AspNetCore.Mvc;
using ShadowDark.Core;
using ShadowDark.Core.Domain.Models;

namespace ShadowDark.Api.Controllers;

[ApiController]
[Route("api/ancestries")]
public class AncestryController(IDataProvider<Ancestry> ancestryProvider) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAncestries(
        [FromQuery] int skip = 0,
        [FromQuery] int take = 10,
        [FromQuery] string keyword = "")
    {
        var races = await ancestryProvider.GetAsync(
            skip,
            take,
            race => race.Name.Contains(keyword, StringComparison.InvariantCultureIgnoreCase), 
            HttpContext.RequestAborted);

        return Ok(races);
    }
}
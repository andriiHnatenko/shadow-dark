using Microsoft.AspNetCore.Mvc;
using ShadowDark.Core;
using ShadowDark.Core.Domain.Models.Spells;
using System.ComponentModel.DataAnnotations;

namespace ShadowDark.Api.Controllers;

[ApiController]
[Route("api/spells/")]
public class SpellController(IDataProvider<Spell> spellProvider) : ControllerBase
{
    [HttpGet("{spellType}")]
    public async Task<IActionResult> GetSpells(
        [FromRoute] SpellType spellType,
        [FromQuery] int take = 10,
        [FromQuery] int skip = 0,
        [FromQuery] string keyword = "")
    {
        var spells = await spellProvider.GetAsync(
            skip,
            take,
            s => s.Type == spellType && s.Name.Contains(keyword),
            HttpContext.RequestAborted);

        return Ok(spells);
    }
}

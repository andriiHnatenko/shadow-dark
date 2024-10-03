using Microsoft.AspNetCore.Mvc;
using ShadowDark.Core;
using ShadowDark.Core.Domain.Models.Items;

namespace ShadowDark.Api.Controllers;

[Route("api")]
[ApiController]
public class ItemController : ControllerBase
{
    [HttpGet("items")]
    public async Task<IActionResult> GetWeapons(
        [FromServices] IDataProvider<Item> itemProvider,
        [FromQuery] int take = 10,
        [FromQuery] int skip = 0,
        [FromQuery] string keyword = "")
    {
        var item = await itemProvider.GetAsync(
            skip,
            take,
            w => w.Name.Contains(keyword),
            HttpContext.RequestAborted);

        return Ok(item);
    }

    [HttpGet("weapons")]
    public async Task<IActionResult> GetWeapons(
        [FromServices] IDataProvider<Weapon> weaponProvider,
        [FromQuery] int take = 10,
        [FromQuery] int skip = 0,
        [FromQuery] string keyword = "")
    {
        var weapons = await weaponProvider.GetAsync(
            skip,
            take,
            w => w.Name.Contains(keyword),
            HttpContext.RequestAborted);

        return Ok(weapons);
    }

    [HttpGet("weapons/properties")]
    public async Task<IActionResult> GetWeaponProperties(
        [FromServices] IDataProvider<WeaponProperty> propertyProvider,
        [FromQuery] int take = 10,
        [FromQuery] int skip = 0,
        [FromQuery] string keyword = "")
    {
        var props = await propertyProvider.GetAsync(
            skip,
            take,
            p => p.Name.Contains(keyword),
            HttpContext.RequestAborted);

        return Ok(props);
    }

    [HttpGet("armor")]
    public async Task<IActionResult> GetArmors(
        [FromServices] IDataProvider<Armor> armorProvider,
        [FromQuery] int take = 10,
        [FromQuery] int skip = 0,
        [FromQuery] string keyword = "")
    {
        var armor = await armorProvider.GetAsync(
            skip,
            take,
            a => a.Name.Contains(keyword),
            HttpContext.RequestAborted);

        return Ok(armor);
    }
}

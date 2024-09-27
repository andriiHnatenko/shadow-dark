using Microsoft.AspNetCore.Mvc;
using ShadowDark.Core;
using ShadowDark.Core.Domain.Models;

namespace ShadowDark.Api.Controllers;

[Route("api/languages")]
[ApiController]
public class LanguageController(IDataProvider<Language> languageProvider) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetLanguages(
        [FromQuery] int take = 10,
        [FromQuery] int skip = 0)
    {
        var languages = await languageProvider.GetAsync(take, skip, cancellationToken: HttpContext.RequestAborted);

        return Ok(languages);
    }
}

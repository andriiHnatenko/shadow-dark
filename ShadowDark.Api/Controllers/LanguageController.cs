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
        [FromQuery] int skip = 0,
        [FromQuery] int take = 10)
    {
        var languages = await languageProvider.GetAsync(skip, take, cancellationToken: HttpContext.RequestAborted);

        return Ok(languages);
    }
}

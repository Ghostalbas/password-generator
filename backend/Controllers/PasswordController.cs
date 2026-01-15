using Microsoft.AspNetCore.Mvc;

namespace PasswordGeneratorApi.Controllers;

[ApiController]
[Route("generate-password")]
public class PasswordController : ControllerBase
{
    [HttpGet]
    public IActionResult GeneratePassword(
        int length = 15,
        bool includeUpper = true,
        bool includeLower = true,
        bool includeNumbers = true,
        bool includeSymbols = true)
    {
        if (length < 15 || length > 100)
        {
            return BadRequest("Password length must be between 15 and 100 characters.");
        }

        var chars = "";
        if (includeLower) chars += "abcdefghijklmnopqrstuvwxyz";
        if (includeUpper) chars += "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        if (includeNumbers) chars += "0123456789";
        if (includeSymbols) chars += "!@#$%^&*()_+-=[]{}|;:,.<>?";

        if (string.IsNullOrEmpty(chars))
        {
            return BadRequest("No character types selected");
        }

        var password = new string(Enumerable.Range(0, length).Select(_ => chars[Random.Shared.Next(chars.Length)]).ToArray());
        return Ok(password);
    }
}
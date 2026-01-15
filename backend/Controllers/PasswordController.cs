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
        bool includeSymbols = true,
        int minNumbers = 1,
        int minSpecialChars = 1)
    {
        if (length < 10 || length > 128)
        {
            return BadRequest("Password length must be between 10 and 128 characters.");
        }

        if (minNumbers < 0 || minNumbers > 50 || minSpecialChars < 0 || minSpecialChars > 50)
        {
            return BadRequest("Minimum numbers and special characters must be between 0 and 50.");
        }

        var lowerChars = "abcdefghijklmnopqrstuvwxyz";
        var upperChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        var numberChars = "0123456789";
        var symbolChars = "!@#$%^&*()_+-=[]{}|;:,.<>?";

        var passwordChars = new List<char>();

        // Add minimum required characters
        for (int i = 0; i < minNumbers; i++)
        {
            passwordChars.Add(numberChars[Random.Shared.Next(numberChars.Length)]);
        }
        for (int i = 0; i < minSpecialChars; i++)
        {
            passwordChars.Add(symbolChars[Random.Shared.Next(symbolChars.Length)]);
        }

        // Fill the rest randomly from selected types
        var chars = "";
        if (includeLower) chars += lowerChars;
        if (includeUpper) chars += upperChars;
        if (includeNumbers) chars += numberChars;
        if (includeSymbols) chars += symbolChars;

        if (string.IsNullOrEmpty(chars))
        {
            return BadRequest("No character types selected");
        }

        int remainingLength = length - passwordChars.Count;
        for (int i = 0; i < remainingLength; i++)
        {
            passwordChars.Add(chars[Random.Shared.Next(chars.Length)]);
        }

        // Shuffle the password
        var shuffled = passwordChars.OrderBy(_ => Random.Shared.Next()).ToArray();
        var password = new string(shuffled);

        return Ok(password);
    }
}
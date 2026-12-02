using Microsoft.AspNetCore.Mvc;

namespace API.Presentation.Utils;

public static class ResponseHelper
{
    public static IActionResult CreatedResponse(object id, string message = "Successfully created")
    {
        return new CreatedResult(string.Empty, new { message, id });
    }
}

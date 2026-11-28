using Microsoft.AspNetCore.Mvc;

namespace MVCprojectG02.Controllers;
public class TempDataDemoController : Controller
{
    public IActionResult Set(string mode = "normal")
    {
        TempData["Msg"] = "Hello from TempData";
        return RedirectToAction(nameof(Read), new { mode });   
    }
    public IActionResult Read(string mode = "normal")
    {
        string? value;

        switch (mode)
        {
            case "peek":
                value = TempData.Peek("Msg") as string;
                break;

            case "keep":
                value = TempData["Msg"] as string;
                TempData.Keep("Msg");
                break;

            default:
                value = TempData["Msg"] as string;
                break;
        }

        return Content(value is null
            ? $"[{mode}] TempData is empty (it was deleted)."
            : $"[{mode}] TempData = {value}");
    }
}
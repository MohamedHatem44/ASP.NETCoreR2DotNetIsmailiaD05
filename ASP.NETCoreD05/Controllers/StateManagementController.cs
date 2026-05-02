using Microsoft.AspNetCore.Mvc;

namespace ASP.NETCoreD05.Controllers
{
    public class StateManagementController : Controller
    {
        /*------------------------------------------------------------------*/
        #region TempData
        // TempData is used to store data that needs to persist only
        // from one request to the next.
        // It is often used for passing messages
        // (like success or error notifications) after a redirect.    
        //// Set TempData
        //public IActionResult SetTempData()
        //{
        //    // ITempDataDictionary : IDictionary<string, object?>
        //    TempData["Message"] = "Hello from SetTempData";
        //    return Content("TempData has been set.");
        //}

        //public IActionResult GetTempData1()
        //{
        //    //// Normal Read: TempData is read and then removed
        //    //string? message = TempData["Message"]?.ToString();
        //    //return Content(message ?? "No Message in TempData");

        //    //// Peek: TempData is read but not removed
        //    //string? message = TempData.Peek("Message")?.ToString();
        //    //return Content(message ?? "No Message in TempData");

        //    // Keep: TempData is read and marked for retention
        //    string? message = TempData["Message"]?.ToString();
        //    //TempData.Keep(); // Keep all keys for the next request
        //    TempData.Keep("Message"); // Keep the specific key for the next request
        //    return Content(message ?? "No Message in TempData");
        //}

        //public IActionResult GetTempData2()
        //{
        //    // Normal Read: TempData is read and then removed
        //    string? message = TempData["Message"]?.ToString();
        //    return Content(message ?? "No Message in TempData");
        //}
        #endregion
        /*------------------------------------------------------------------*/
        #region Session => Store Session => Server
        //public IActionResult SetSession()
        //{
        //    HttpContext.Session.SetString("SessionMessage", "Hello from SetSession");
        //    HttpContext.Session.SetInt32("SessionNumber", 42);
        //    return Content("Session data has been set.");
        //}

        //public IActionResult GetSession()
        //{
        //    string? message = HttpContext.Session.GetString("SessionMessage");
        //    int? number = HttpContext.Session.GetInt32("SessionNumber");
        //    return Content($"Message: {message}, SessionNumber: {number}");
        //}
        #endregion
        /*------------------------------------------------------------------*/
        #region Cookies => Client Side
        //public IActionResult SetCookie()
        //{
        //    CookieOptions cookieOptions = new CookieOptions
        //    {
        //        Expires = DateTimeOffset.UtcNow.AddHours(30),
        //        HttpOnly = false,
        //        IsEssential = true
        //    };

        //    Response.Cookies.Append("Message", "Hello from SetCookie", cookieOptions);
        //    Response.Cookies.Append("Color", "Black");
        //    return Content("Cookie has been set.");
        //}

        //public IActionResult GetCookie()
        //{
        //    string? message = Request.Cookies["Message"];
        //    string? color = Request.Cookies["Color"];
        //    return Content($"Message: {message}, Color: {color}");
        //}
        #endregion
        /*------------------------------------------------------------------*/
    }
}

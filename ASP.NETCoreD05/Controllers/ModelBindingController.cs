using ASP.NETCoreD05.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP.NETCoreD05.Controllers
{
    public class ModelBindingController : Controller
    {
        /*------------------------------------------------------------------*/
        // Model Binding: The process of mapping data from
        // an HTTP request to action method parameters or model properties.
        /*------------------------------------------------------------------*/
        public IActionResult Index()
        {
            var age = HttpContext.Request.Query["age"].ToString();
            return View();
        }
        /*------------------------------------------------------------------*/
        // ~/ModelBinding/PrimitiveModelBinding1/1
        // ~/ModelBinding/PrimitiveModelBinding1?id=1
        public IActionResult PrimitiveModelBinding1(int id)
        {
            // id != 0
            return Content($"Received ID: {id}");
        }
        /*------------------------------------------------------------------*/
        // ~/ModelBinding/PrimitiveModelBinding2/1    XXXXXXXX
        // ~/ModelBinding/PrimitiveModelBinding2?empId=1
        public IActionResult PrimitiveModelBinding2(int empId)
        {
            return Content($"Received Employee ID: {empId}");
        }
        /*------------------------------------------------------------------*/
        // ~/ModelBinding/PrimitiveModelBinding3/1?name=John
        // ~/ModelBinding/PrimitiveModelBinding3?id=1&name=John
        public IActionResult PrimitiveModelBinding3(int id, string name)
        {
            // id != 0
            return Content($"Received ID: {id}, Name: {name}");
        }
        /*------------------------------------------------------------------*/
        // ~/ModelBinding/PrimitiveModelBinding4?empId=1&name=John
        public IActionResult PrimitiveModelBinding4(int empId, string name)
        {
            return Content($"Received Employee ID: {empId}, Name: {name}");
        }
        /*------------------------------------------------------------------*/
        // ~/ModelBinding/ArrayModelBinding5?empId=1&colors=Red&colors=Green&colors=Blue
        // ~/ModelBinding/ArrayModelBinding5?empId=1&colors[2]=Red&colors[1]=Green&colors[0]=Blue
        public IActionResult ArrayModelBinding5(int empId, string[] colors)
        {
            return Content($"Received Employee ID: {empId}, Colors: {string.Join(", ", colors)}");
        }
        /*------------------------------------------------------------------*/
        // ~/ModelBinding/DictionaryModelBinding6?phones[Ahmed]=123&phones[Ali]=456
        public IActionResult DictionaryModelBinding6(Dictionary<string, int> phones)
        {
            return Content($"Received Phone Numbers: {string.Join(", ", phones.Select(p => $"{p.Key}: {p.Value}"))}");
        }
        /*------------------------------------------------------------------*/
        // ~/ModelBinding/ComplexModelBinding7?id=1&name=HR
        public IActionResult ComplexModelBinding7(Department department)
        {
            return Content($"Received Department: {department.Name}, {department.Id}");
        }
        /*------------------------------------------------------------------*/
        // ~/ModelBinding/ComplexModelBinding8?id=1&name=HR&employees[0].id=100
        public IActionResult ComplexModelBinding8(Department department)
        {
            return Content($"Received Department: {department.Name}, {department.Id}");
        }
        /*------------------------------------------------------------------*/
        // ~/ModelBinding/ComplexModelBinding9?id=1&name=HR&employees[0].id=100
        public IActionResult ComplexModelBinding9([Bind("Id", "Name")] Department department)
        {
            return Content($"Received Department: {department.Name}, {department.Id}");
        }
        /*------------------------------------------------------------------*/
        // ~/ModelBinding/PrimitiveModelBinding10/1
        // ~/ModelBinding/PrimitiveModelBinding10?id=1 XXXXXXXX
        public IActionResult PrimitiveModelBinding10([FromRoute] int id)
        {
            return Content($"Received ID: {id}");
        }
        /*------------------------------------------------------------------*/
        // ~/ModelBinding/PrimitiveModelBinding11/1 XXXXXXXX
        // ~/ModelBinding/PrimitiveModelBinding11?id=1 
        public IActionResult PrimitiveModelBinding11([FromQuery] int id)
        {
            return Content($"Received ID: {id}");
        }
        /*------------------------------------------------------------------*/
    }
}

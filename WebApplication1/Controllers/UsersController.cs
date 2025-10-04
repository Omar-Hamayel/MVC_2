using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class UsersController : Controller
    {
       public ViewResult GetAll()
        {
            List<string> users = new List<string>()
            {
                "Tariq", "Omar" , "Anas" , "Amjad" , "Hamayel"
            };
            return View("Index" , users);
        }
        
    }
}

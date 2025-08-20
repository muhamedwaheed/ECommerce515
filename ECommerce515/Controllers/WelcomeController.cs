using Microsoft.AspNetCore.Mvc;

namespace ECommerce515.Controllers
{
    public class WelcomeController : Controller
    {
        public IActionResult Home()
        {
            //Data
            string name = "Mohamed";
            int age = 15;
            double salary = 1000;
           
            var Person =new { name, age, salary };
            return View(model:Person);
        }
    }
}

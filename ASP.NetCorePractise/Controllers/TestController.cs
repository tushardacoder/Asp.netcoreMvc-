using ASP.NetCorePractise.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ASP.NetCorePractise.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {

            var model = new TestHome
            {
                Email = "tusharbasak@41gmail.com",
                Name = "Tushar Basak"
            };
            return View(model);
        }


        [HttpPost]

        public IActionResult Index(TestHome model)
        {

            var email = model.Email;
            var name=   model.Name;
          
            return View(model);
        }

    }
}

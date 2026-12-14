using LoginPage.Models;
using LoginPage.Services;
using Microsoft.AspNetCore.Mvc;


namespace LoginPage.Controllers
{
    public class ApiDemoController : Controller
    {
        private readonly UserService _userservice;

        public ApiDemoController(UserService UserService)
        {
            _userservice = UserService;
        }
        public async Task<IActionResult> User2()
        {
            List<User2> model =
                await _userservice.GetUsersAsync();

            return View(model);
        }
    }
}
            

            


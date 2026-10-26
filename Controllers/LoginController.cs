using Microsoft.AspNetCore.Mvc;
using AspNetCore_Ado.Net.Models;

namespace AspNetCore_Ado.Net.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult LoginCheck()
        {
            return View();
        }
        [HttpPost]
        public IActionResult LoginCheck(LoginModel obj)
        {
            if (ModelState.IsValid)
            {
                LoginRepository s = new LoginRepository();
                if (s.CheckUser(obj.Username, obj.Password))
                {
                    return View("Success", obj);
                }
                else
                {
                    ViewBag.Msg = "Invalid User or Password";
                    return View();
                }
            }
            return View();
        }
        public IActionResult Success()
        {
            return View();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using UTS_PRG4_20231_003.Models;

namespace UTS_PRG4_20231_003.Controllers
{
  
    public class LoginController : Controller
    {
        private readonly User _userRepository;
        public LoginController(IConfiguration configuration)
        {
            _userRepository = new User(configuration);
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(string username, string password)
        {
            UserModel userModel = _userRepository.getDataByUsername_Password(username, password);

            if (userModel != null && userModel.username == username && userModel.password == password)
            {
                return RedirectToAction("Index", "Dashboard");
            }
            else
            {
                // Jika tidak ada pengguna dengan username dan password yang cocok
                TempData["ErrorMessage"] = "Akun Anda tidak tersedia.";
                return RedirectToAction("Index");       // Redirect kembali ke halaman login
            }
        }
    }

    
}

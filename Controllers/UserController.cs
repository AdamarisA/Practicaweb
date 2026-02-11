using Microsoft.AspNetCore.Mvc;
using Practicaweb.Services;

namespace Practicaweb.Controllers
{
    public class UserController : Controller
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService; // Inyeccion de dependencia del UserService
        }
        public async Task<IActionResult> Index(string Username) // Accion para manejar las solicitudes a /User/Index
        {
            if (Username == null)
                return View(null);

            var user = await _userService.GetUserAsync(Username); // Obtener datos del usuario
            return View(user); // Retornar la vista con los datos del usuario
        }
    }
}

    


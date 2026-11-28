using LibrarySystemMVC.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystemMVC.PL.Controllers
{
    public class AuthorsController : Controller
    {
        /* Model Binding (Transferring Data between the Controller (Action Method) and View)
         *
         * 1. Model => Strongly Typed Model<T>
         * 2. ViewData
         * 3. ViewBag (Dynamic)
         * 4. ViewModel (Dto)
         */
        private const int PageSize = 10;
        private readonly IAuthorService _authorService;

        public AuthorsController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        public async Task<IActionResult> Index(int pageIndex = 1) // Get All Page
        {
            var result = await _authorService.GetAllAsync(pageIndex, PageSize);

            if (!result.Succeeded || result.Data is null)
                return Problem(result.Error);

            return View(result.Data); // Binding with Model
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
            => await AuthorControllerHandlerAsync(id, nameof(Details));

        private async Task<IActionResult> AuthorControllerHandlerAsync(int? id, string viewName)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _authorService.GetByIdAsync(id.Value);

            if (!result.Succeeded || result.Data is null)
                return NotFound();

            return View(viewName, result.Data);
        }
    }
}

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

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Author author)
        {
            if (!ModelState.IsValid)
                return View(author);

            var result = await _authorService.CreateAsync(author);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                return View(author);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
            => await AuthorControllerHandlerAsync(id, nameof(Edit));

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, Author author)
        {
            if (id != author.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var result = await _authorService.UpdateAsync(author);

                if (!result.Succeeded)
                    ModelState.AddModelError(string.Empty, result.Error!);
                else
                    return RedirectToAction(nameof(Index));
            }

            return View(author);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
            => await AuthorControllerHandlerAsync(id, nameof(Delete));

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> ConfirmDelete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _authorService.DeleteAsync(id.Value);

            if (result.Succeeded && result.Data is not null)
                return RedirectToAction(nameof(Index));

            // Author still exists but could not be deleted (it has books) => show the error on the same page
            var existing = await _authorService.GetByIdAsync(id.Value);

            if (!existing.Succeeded || existing.Data is null)
                return NotFound();

            ModelState.AddModelError(string.Empty, result.Error ?? "Could not delete the author.");
            return View(nameof(Delete), existing.Data);
        }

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

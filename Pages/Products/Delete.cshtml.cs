using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PMS_Razor_Repository.Data;
using PMS_Razor_Repository.Models;

namespace PMS_Razor_Repository.Pages.Products
{
    public class DeleteModel : PageModel
    {
        private readonly ProductRepository _repo;
        private readonly ProductImageService _imageService;

        public DeleteModel(ProductRepository repo, ProductImageService imageService)
        {
            _repo = repo;
            _imageService = imageService;
        }

        [BindProperty]
        public Product Product { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            Product = existing;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            bool deleted = await _repo.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            _imageService.Delete(existing.image);
            TempData["Success"] = "Product deleted successfully.";
            return RedirectToPage("Index");
        }
    }
}

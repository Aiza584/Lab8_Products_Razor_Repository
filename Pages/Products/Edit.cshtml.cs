using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PMS_Razor_Repository.Data;
using PMS_Razor_Repository.Models;

namespace PMS_Razor_Repository.Pages.Products
{
    public class EditModel : PageModel
    {
        private readonly ProductRepository _repo;
        private readonly ProductImageService _imageService;

        public EditModel(ProductRepository repo, ProductImageService imageService)
        {
            _repo = repo;
            _imageService = imageService;
        }

        [BindProperty]
        public Product Product { get; set; } = new();

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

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
            if (id != Product.Id)
            {
                return BadRequest();
            }

            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            string? newImagePath = null;
            if (ImageFile != null && ImageFile.Length > 0)
            {
                string? imageError = _imageService.Validate(ImageFile);
                if (imageError != null)
                {
                    ModelState.AddModelError(nameof(ImageFile), imageError);
                }
            }

            if (!ModelState.IsValid)
            {
                Product.image = existing.image;
                return Page();
            }

            string oldImage = existing.image;
            if (ImageFile != null && ImageFile.Length > 0)
            {
                newImagePath = await _imageService.SaveAsync(ImageFile);
                Product.image = newImagePath;
            }
            else
            {
                Product.image = oldImage;
            }

            try
            {
                bool updated = await _repo.UpdateAsync(Product);
                if (!updated)
                {
                    if (newImagePath != null) _imageService.Delete(newImagePath);
                    return NotFound();
                }

                if (newImagePath != null)
                {
                    _imageService.Delete(oldImage);
                }
            }
            catch
            {
                if (newImagePath != null) _imageService.Delete(newImagePath);
                throw;
            }

            TempData["Success"] = "Product updated successfully.";
            return RedirectToPage("Index");
        }
    }
}

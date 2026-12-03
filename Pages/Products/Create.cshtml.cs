using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PMS_Razor_Repository.Data;
using PMS_Razor_Repository.Models;

namespace PMS_Razor_Repository.Pages.Products
{
    public class CreateModel : PageModel
    {
        private readonly ProductRepository _repo;
        private readonly ProductImageService _imageService;

        public CreateModel(ProductRepository repo, ProductImageService imageService)
        {
            _repo = repo;
            _imageService = imageService;
        }

        [BindProperty]
        public Product Product { get; set; } = new();

        [BindProperty]
        public IFormFile? ImageFile { get; set; }

        public void OnGet()
        {
            Product.status = "Available";
        }

        public async Task<IActionResult> OnPostAsync()
        {
            string? imageError = _imageService.Validate(ImageFile);
            if (imageError != null)
            {
                ModelState.AddModelError(nameof(ImageFile), imageError);
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            string savedPath = await _imageService.SaveAsync(ImageFile!);
            Product.image = savedPath;

            try
            {
                await _repo.CreateAsync(Product);
            }
            catch
            {
                _imageService.Delete(savedPath);
                throw;
            }

            TempData["Success"] = "Product created successfully.";
            return RedirectToPage("Index");
        }
    }
}

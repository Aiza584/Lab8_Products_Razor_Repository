using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PMS_Razor_Repository.Data;
using PMS_Razor_Repository.Models;

namespace PMS_Razor_Repository.Pages.Products
{
    public class DetailsModel : PageModel
    {
        private readonly ProductRepository _repo;

        public DetailsModel(ProductRepository repo)
        {
            _repo = repo;
        }

        public Product Product { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            Product = product;
            return Page();
        }
    }
}

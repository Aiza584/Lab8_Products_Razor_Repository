using Microsoft.AspNetCore.Mvc.RazorPages;
using PMS_Razor_Repository.Data;
using PMS_Razor_Repository.Models;

namespace PMS_Razor_Repository.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly ProductRepository _repo;

        public IndexModel(ProductRepository repo)
        {
            _repo = repo;
        }

        public List<Product> Products { get; set; } = new();

        public async Task OnGetAsync()
        {
            Products = await _repo.GetAllAsync();
        }
    }
}

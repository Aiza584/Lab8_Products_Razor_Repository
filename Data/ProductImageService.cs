namespace PMS_Razor_Repository.Data
{
    public class ProductImageService
    {
        private const long MaxFileSizeBytes = 5 * 1024 * 1024;
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        private readonly IWebHostEnvironment _env;

        public ProductImageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public string? Validate(IFormFile? file)
        {
            if (file == null || file.Length == 0)
            {
                return "Please select an image file.";
            }

            if (file.Length > MaxFileSizeBytes)
            {
                return "Image size must not exceed 5 MB.";
            }

            string ext = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
            {
                return "Only JPG, JPEG, PNG and WebP images are allowed.";
            }

            return null;
        }

        public async Task<string> SaveAsync(IFormFile file)
        {
            string webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string uploadsDir = Path.Combine(webRoot, "images", "products");
            Directory.CreateDirectory(uploadsDir);

            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            string fileName = $"{Guid.NewGuid():N}{ext}";
            string fullPath = Path.Combine(uploadsDir, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"images/products/{fileName}";
        }

        public void Delete(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                return;
            }

            string normalized = relativePath.Replace('\\', '/').TrimStart('/');
            if (!normalized.StartsWith("images/products/", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string uploadsDir = Path.GetFullPath(Path.Combine(webRoot, "images", "products"));
            string targetPath = Path.GetFullPath(Path.Combine(webRoot, normalized.Replace('/', Path.DirectorySeparatorChar)));

            if (!targetPath.StartsWith(uploadsDir + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (File.Exists(targetPath))
            {
                File.Delete(targetPath);
            }
        }
    }
}

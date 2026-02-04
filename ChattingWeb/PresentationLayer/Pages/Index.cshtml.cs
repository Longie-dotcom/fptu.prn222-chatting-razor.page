using BusinessLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PresentationLayer.Pages
{
    [IgnoreAntiforgeryToken]
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IStorageService _storage;

        public IndexModel(
            ILogger<IndexModel> logger,
            IStorageService storage)
        {
            _logger = logger;
            _storage = storage;
        }

        public void OnGet()
        {
        }

        /* ================= IMAGE UPLOAD ================= */
        [BindProperty]
        public IFormFile? Image { get; set; }

        public async Task<IActionResult> OnPostUploadImageAsync(
            CancellationToken ct)
        {
            if (Image == null || Image.Length == 0)
                return BadRequest("No image");

            var ext = Path.GetExtension(Image.FileName).ToLowerInvariant();

            if (ext is not (".png" or ".jpg" or ".jpeg" or ".webp" or ".gif"))
                return BadRequest("Invalid image type");

            await using var stream = Image.OpenReadStream();

            var path = await _storage.SaveAsync(stream, ext, ct);

            return new JsonResult(new
            {
                type = "image",
                path
            });
        }

        /* ================= FILE CHUNK UPLOAD ================= */
        public async Task<IActionResult> OnPostUploadChunkAsync(
            IFormFile chunk,
            string uploadId,
            int chunkIndex,
            CancellationToken ct)
        {
            if (chunk == null || chunk.Length == 0)
                return BadRequest("Empty chunk");

            await using var stream = chunk.OpenReadStream();

            await _storage.SaveChunkAsync(
                stream,
                uploadId,
                chunkIndex,
                ct
            );

            return new OkResult();
        }

        /* ================= FILE COMPLETE ================= */
        public async Task<IActionResult> OnPostCompleteUploadAsync(
            string uploadId,
            string extension,
            CancellationToken ct)
        {
            var path = await _storage.CompleteUploadAsync(
                uploadId,
                extension,
                ct
            );

            return new JsonResult(new
            {
                type = "file",
                path
            });
        }
    }
}

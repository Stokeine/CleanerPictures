using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace MimisPictures.Pages
{
    public class ImprovePicturesModel : PageModel
    {
        [BindProperty]
        public IFormFile? UploadedImage { get; set; }

        public string? Message { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (UploadedImage == null || UploadedImage.Length == 0)
            {
                Message = "Aucun fichier n'a été sélectionné.";
                return Page();
            }

            const long maxFileSize = 5 * 1024 * 1024;
            if (UploadedImage.Length > maxFileSize)
            {
                Message = "L'image est trop lourde. Le maximum autorisé est de 5 Mo.";
                return Page();
            }

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(UploadedImage.FileName).ToLowerInvariant();

            if (string.IsNullOrEmpty(extension) || !allowedExtensions.Contains(extension))
            {
                Message = "Seuls les fichiers JPG et PNG sont autorisés.";
                return Page();
            }

            if (!UploadedImage.ContentType.StartsWith("image/"))
            {
                Message = "Le format du fichier semble incorrect.";
                return Page();
            }

            var secureFileName = Guid.NewGuid().ToString() + extension;
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "uploads");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var filePath = Path.Combine(uploadsFolder, secureFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await UploadedImage.CopyToAsync(stream);
            }

            var savedImageUrl = $"/uploads/{secureFileName}";
            Message = "Votre image a été validée et enregistrée avec succès !";

            return Page();
        }
    }
}
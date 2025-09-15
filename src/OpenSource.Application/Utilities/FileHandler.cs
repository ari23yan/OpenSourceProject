using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using static System.Net.Mime.MediaTypeNames;

namespace OpenSource.Application.Utilities
{
    public static class FileHandler
    {
        public static async Task<string?> ImageUploadAsync(IFormFile formFile, string location)
        {
            try
            {
                if (formFile.Length > 0)
                {
                    var uniqueFileName = GetUniqueFileName(formFile.FileName);
                    var directoryPath = Path.Combine(Directory.GetCurrentDirectory(), "StaticFiles/images/", location);
                    var filePath = Path.Combine(directoryPath, uniqueFileName);
                    if (!Directory.Exists(directoryPath))
                    {
                        Directory.CreateDirectory(directoryPath);
                    }
                    using var stream = new FileStream(filePath, FileMode.Create);
                    await formFile.CopyToAsync(stream);

                    return location + "/" + uniqueFileName;
                }
                return null;
            }
            catch
            {
                return null;
            }
        }


        private static string GetUniqueFileName(string fileName)
        {
            string name = Path.GetFileNameWithoutExtension(fileName);
            string extension = Path.GetExtension(fileName);
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            return $"{name}_{timestamp}{extension}";
        }
    }
}

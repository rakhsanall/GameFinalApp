using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Elfie.Model.Strings;

namespace GameFinalApp.Helpers
{
    public static class FileHelper
    {
        public static bool CheckSize(this IFormFile Image,int mb)
        {
            return Image.Length < mb * 1024 * 1024;
        }
        public static bool CheckType(this IFormFile Image, string type)
        {
            return Image.ContentType.Contains(type);
        }
        public static async Task<string> FileUploadAsync(this IFormFile Image,string folderPath)
        {
            string uniqueName = Guid.NewGuid().ToString() + Image.FileName;
            string imagePath = Path.Combine(folderPath, uniqueName);

            using FileStream stream = new FileStream(imagePath, FileMode.Create);
            await Image.CopyToAsync(stream);
            return uniqueName;
        }
    }
}

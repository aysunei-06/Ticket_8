using Ticket_8.Utilities.Enums;

namespace Ticket_8.Utilities.Extensions
{
    public static class FileValidator
    {
        public static async Task<bool> ValidatorType(this IFormFile file, string type)
        {
            if (file.ContentType.Contains(type))
            {
                return true;
            }
            return false;
        }

        public static async Task<bool> ValidatorSize(this IFormFile file, int size,FileSize fileSize)
        {
            switch (fileSize)
            {
                case FileSize.Kb:
                    return file.Length <= size * 1024;
                case FileSize.Mb:
                    return file.Length <= size * 1024 * 1024;
                case FileSize.Gb:
                    return file.Length <= size * 1024 * 1024 * 1024;
            }
            return false;
        }

        public static async Task<string> CreateFile(this IFormFile file, params string[] roots)
        {
            string filename= Guid.NewGuid().ToString()+file.FileName;
            string path = string.Empty;

            for(int i=0; i<roots.Length; i++)
            {
                path=Path.Combine(path, roots[i]);
            }
            path = Path.Combine(path, filename);

            using(FileStream stream = new FileStream(path, FileMode.Create))
            {
               await file.CopyToAsync(stream);
            }
            return filename;
        }

        public static async void DeleteFile(this string filename, params string[] roots)
        {
            string path = string.Empty;

            for (int i = 0; i < roots.Length; i++)
            {
                path = Path.Combine(path, roots[i]);
            }
            path = Path.Combine(path, filename);

            File.Delete(path);
        }

    }
}

namespace Company.PL.Helper
{
    public class DocumentSettings
    {
        public static string UploadFile(IFormFile file, string folderName)
        {
            if (file == null)
                return null;

            // 1. Get Located Folder Path
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/files", folderName);

            // 2. Get File Name and Make its Name UNIQUE
            var fileName = $"{Guid.NewGuid()}{Path.GetFileName(file.FileName)}";

            // 3. Get File Path
            var filePath = Path.Combine(folderPath, fileName);

            // 4. Save File as Streams
            using var fileStream = new FileStream(filePath, FileMode.Create);
            file.CopyTo(fileStream);

            return fileName;
        }
        public static void DeleteFile(string fileName, string folderName)
        {
            if (fileName == null)
                return;
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/files", folderName);
            var filePath = Path.Combine(folderPath, fileName);
            if (File.Exists(filePath))
                File.Delete(filePath);
            return;
        }
    }
}

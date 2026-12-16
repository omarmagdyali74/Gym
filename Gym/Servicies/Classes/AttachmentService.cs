using Gym.Servicies.Interfaces;

namespace Gym.Servicies.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private readonly long maxlength = 5 * 1024 * 1024;
        private readonly string[] AllowedExtentions = [".png", ".jpg", ".jepg"];
        private readonly IWebHostEnvironment _environment;

        public AttachmentService(IWebHostEnvironment webHostEnvironment)
        {
            _environment = webHostEnvironment;

        }  
        private string GetFolderPath(string FolderName)
        {
            return Path.Combine(_environment.ContentRootPath, FolderName);
        }
        public async Task<string> UploadAsync(Stream FileStream, string FileName, string FolderName, CancellationToken ct = default)
        {
            if (FileStream == null || !FileStream.CanRead) return null;
            if (FileStream.Length == 0) return null;
            if (FileStream.Length >maxlength) return null;
            var exetention=Path.GetExtension(FileName);
            if (exetention == null || !AllowedExtentions.Contains(exetention.ToLowerInvariant())) return null;
            //locate the folder and make sure exist
            var uploadfolderpath = GetFolderPath(FolderName);
            Directory.CreateDirectory(uploadfolderpath);

            // unique
            var StoredFileName = $"{Guid.NewGuid()} {exetention} ";
            // create full file path
            var fullfilepath = Path.Combine(uploadfolderpath, StoredFileName);

            try
            {
                using var fs = new FileStream(fullfilepath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await FileStream.CopyToAsync(fs, ct);
                return StoredFileName;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;

            }
            
        }

        public bool Delete(string FileName, string FolderName)
        {
            if (string.IsNullOrEmpty(FileName)||string.IsNullOrEmpty(FolderName)) return false;
            try
            {
                var fullpath = Path.Combine(GetFolderPath(FolderName), Path.GetFileName(FileName));
                if(!File.Exists(fullpath)) return false;
                File.Delete(fullpath);
                return true;

            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public (Stream stream, string ContentType)? GetFile(string FileName, string FolderName)
        {
            if (string.IsNullOrEmpty(FileName) || string.IsNullOrEmpty(FolderName)) return null;
            var fullpath = Path.Combine(GetFolderPath(FolderName), Path.GetFileName(FileName));
            if (!File.Exists(fullpath)) return null;
            var contenttype = Path.GetExtension(fullpath).ToLowerInvariant() switch
            {
                "jpg" or "jpeg" => "image/jpeg",
                "png"=>"image/png",
                _=>"application/octet-stream"
            };
            var filestraem = new FileStream(fullpath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return (filestraem, contenttype);


        }
    }
}

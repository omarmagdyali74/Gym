using System.Net.Mime;

namespace Gym.Servicies.Interfaces
{
    public interface IAttachmentService
    {
        Task<string> UploadAsync(Stream FileStream, string FileName, string FolderName, CancellationToken ct = default);
        bool Delete(string FileName, string FolderName);
      (Stream stream,string ContentType)?  GetFile(string FileName, string FolderName);
    }
}

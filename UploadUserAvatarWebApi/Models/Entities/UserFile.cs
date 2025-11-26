namespace UploadUserAvatarWebApi.Models.Entities;

public class UserFile:BaseEntity
{
    public string FileName { get; set; }
    public string FileExtension { get; set; }
    public string FilePath { get; set; }
    
    public UserFile(){}

    public UserFile(string fileName, string fileExtension, string filePath)
    {
        FileName = fileName;
        FileExtension = fileExtension;
        FilePath = filePath;
    }
    
}
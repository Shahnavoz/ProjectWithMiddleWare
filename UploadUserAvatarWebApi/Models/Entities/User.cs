namespace UploadUserAvatarWebApi.Models.Entities;

public class User:BaseEntity
{
    public string FullName { get; set; }
    public DateTime BirthDate { get; set; }
    public string Phone { get; set; }
    public int AvatarId { get; set; }
    public UserFile Avatar { get; set; }
}
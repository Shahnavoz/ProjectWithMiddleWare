namespace UploadUserAvatarWebApi.Models.DTOs;

public class UserCreateRequestDto
{
    public string FullName { get; set; }
    //public DateTime BirthDate { get; set; }
    public string Phone { get; set; }
    public IFormFile Avatar { get; set; }
}
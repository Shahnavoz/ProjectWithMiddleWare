using UploadUserAvatarWebApi.Models.DTOs;
using UploadUserAvatarWebApi.Models.Entities;
using UploadUserAvatarWebApi.Responces;

namespace UploadUserAvatarWebApi.Services.Interfaces;

public interface IUserService
{
    Task<List<User>> GetAllUsersAsync();
    Task<Response<User>> GetUserByIdAsync(int userId);
    Task<Response<string>> CreateUserAsync(UserCreateRequestDto userDto);
    Task<Response<string>> UpdateUserAsync(User user);
    Task<Response<string>> DeleteUserAsync(int userId);
            
    
}
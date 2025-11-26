using Microsoft.AspNetCore.Mvc;
using UploadUserAvatarWebApi.Models.DTOs;
using UploadUserAvatarWebApi.Models.Entities;
using UploadUserAvatarWebApi.Responces;
using UploadUserAvatarWebApi.Services.Interfaces;

namespace UploadUserAvatarWebApi.Controllers;
[ApiController]
[Route("/api/[controller]")]
public class UserController(IUserService userService):ControllerBase
{
    [HttpPost("CreateUser")]
    public async Task<Response<string>> CreateUserAsync(UserCreateRequestDto  user)
    {
        return await userService.CreateUserAsync(user);
    }

    [HttpGet("GetAllUsers")]
    public async Task<List<User>> GetAllUsersAsync()
    {
        return await userService.GetAllUsersAsync();
    }

    [HttpGet]
    public async Task<Response<User>> GetUserByIdAsync(int userId)
    {
        return await userService.GetUserByIdAsync(userId);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateUserAsync(User user)
    {
        return await userService.UpdateUserAsync(user);
    }

    [HttpDelete]
    public async Task<Response<string>> DeleteUserAsync(int userId)
    {
        return await userService.DeleteUserAsync(userId);
    }
}
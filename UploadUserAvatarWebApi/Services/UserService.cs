using System.Net;
using Dapper;
using Microsoft.AspNetCore.Routing.Constraints;
using UploadUserAvatarWebApi.Data;
using UploadUserAvatarWebApi.Models.DTOs;
using UploadUserAvatarWebApi.Models.Entities;
using UploadUserAvatarWebApi.Responces;
using UploadUserAvatarWebApi.Services.Interfaces;

namespace UploadUserAvatarWebApi.Services;

public class UserService(ApplicationDbContext context):IUserService
{
    public async Task<List<User>> GetAllUsersAsync()
    {
        using var conn=context.GetConnection();
        conn.Open();
        string query="SELECT * FROM Users;";
        var users = await conn.QueryAsync<User>(query);
        return users.ToList();
    }

    public async Task<Response<User>> GetUserByIdAsync(int userId)
    {
        using var conn=context.GetConnection();
        conn.Open();
        string query = "SELECT * FROM Users WHERE Id = @Id;";
        var user = await conn.QueryFirstOrDefaultAsync<User>(query, new { Id = userId });
        return user==null ? new Response<User>(HttpStatusCode.NotFound,"User not found",user)
            : new Response<User>(HttpStatusCode.OK,"Success!",user);
    }

    public async Task<Response<string>> CreateUserAsync(UserCreateRequestDto userDto)
    {
        using var conn = context.GetConnection();
        conn.Open();
        var fullPath=await SaveFileAsync(userDto.Avatar);
        var userFile = new UserFile
        {
            FileName = userDto.Avatar.FileName,
            FileExtension = Path.GetExtension(userDto.Avatar.FileName),
            FilePath = fullPath
        };

        const string insertFileSql = @"
                    INSERT INTO UserFiles (FileName, FileExtension, FilePath)
                    VALUES (@FileName, @FileExtension, @FilePath)
                    RETURNING Id;
                   ";


        var fileId = await conn.ExecuteScalarAsync<int>(insertFileSql, userFile);
        userFile.Id = fileId;   
        
        var user = new User
        {
            FullName = userDto.FullName,
            Phone = userDto.Phone,  
            AvatarId = userFile.Id
        };
        
        const string insertUserSql =
            """

                    INSERT INTO Users (FullName,Phone, AvatarId)
                    VALUES (@FullName,@Phone, @AvatarId)
                    RETURNING Id;
                
            """;
        
        var userId = await conn.ExecuteAsync(insertUserSql, user);
        user.Id = userId;
        user.Avatar = userFile;
        return userId==0 ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
            : new Response<string>(HttpStatusCode.OK,"Successfully Created User!");
    }

    public async Task<Response<string>> UpdateUserAsync(User user)
    {
        using var conn=context.GetConnection();
        conn.Open();
        string query = "UPDATE Users SET FullName = @FullName WHERE Id = @Id;";
        var result = await conn.ExecuteAsync(query, new { user.FullName, user.Id });
        return result==0 ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
            : new Response<string>(HttpStatusCode.OK,"Successfully Updated User!");
    }

    public async Task<Response<string>> DeleteUserAsync(int userId)
    {
        using var conn=context.GetConnection();
        conn.Open();
        string query = "DELETE FROM Users WHERE Id = @Id;";
        var result = await conn.ExecuteAsync(query, new { Id = userId });
        return result==0 ? new Response<string>(HttpStatusCode.InternalServerError,"Internal Server Error!")
            : new Response<string>(HttpStatusCode.OK,"Successfully Deleted User!");
    }
    
    private async Task<string> SaveFileAsync(IFormFile file)
    {
        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", "UserFiles",
            $"{DateTime.Now:yy-MM-dd-ss}-{file.FileName}");

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return filePath;
    }
}
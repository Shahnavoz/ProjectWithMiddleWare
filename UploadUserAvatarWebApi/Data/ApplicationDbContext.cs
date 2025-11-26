using Npgsql;
using UploadUserAvatarWebApi.Models;

namespace UploadUserAvatarWebApi.Data;

public class ApplicationDbContext(ApplicationConfig config)
{
    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(config.ConnectionString);
    }
    
}
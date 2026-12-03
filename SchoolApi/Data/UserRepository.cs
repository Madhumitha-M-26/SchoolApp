using Microsoft.Data.SqlClient;

public interface IUserRepository {
    Task<User?> GetByEmailAsync(string email);
    Task<int> CreateAsync(User u);
}

public class UserRepository : IUserRepository {
    private readonly string _cs;
    public UserRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("Default")!;

    public async Task<User?> GetByEmailAsync(string email) {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand("SELECT Id,Name,Dob,Designation,Email,PasswordHash FROM Users WHERE Email=@e", con);
        cmd.Parameters.AddWithValue("@e", email);
        await con.OpenAsync();
        using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;
        return new User { Id = r.GetInt32(0), Name = r.GetString(1), Dob = r.GetDateTime(2),
            Designation = r.GetString(3), Email = r.GetString(4), PasswordHash = r.GetString(5) };
    }
    public async Task<int> CreateAsync(User u) {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand("INSERT INTO Users(Name,Dob,Designation,Email,PasswordHash) OUTPUT INSERTED.Id VALUES(@n,@d,@g,@e,@p)", con);
        cmd.Parameters.AddWithValue("@n", u.Name); cmd.Parameters.AddWithValue("@d", u.Dob);
        cmd.Parameters.AddWithValue("@g", u.Designation); cmd.Parameters.AddWithValue("@e", u.Email);
        cmd.Parameters.AddWithValue("@p", u.PasswordHash);
        await con.OpenAsync();
        return (int)(await cmd.ExecuteScalarAsync())!;
    }
}

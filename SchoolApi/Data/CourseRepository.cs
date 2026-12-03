using Microsoft.Data.SqlClient;

public interface ICourseRepository {
    Task<List<Course>> GetAllAsync();
    Task<Course?> GetByIdAsync(int id);
    Task<int> CreateAsync(Course c);
    Task<bool> UpdateAsync(Course c);
    Task<bool> DeleteAsync(int id);
}

// ADO.NET only: SqlConnection + SqlCommand + SqlDataReader, parameterized queries (no ORM)
public class CourseRepository : ICourseRepository {
    private readonly string _cs;
    public CourseRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("Default")!;

    private static Course Map(SqlDataReader r) => new() {
        Id = r.GetInt32(0), Title = r.GetString(1), Description = r.IsDBNull(2) ? null : r.GetString(2) };

    public async Task<List<Course>> GetAllAsync() {
        var list = new List<Course>();
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand("SELECT Id, Title, Description FROM Courses ORDER BY Id", con);
        await con.OpenAsync();
        using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) list.Add(Map(r));
        return list;
    }
    public async Task<Course?> GetByIdAsync(int id) {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand("SELECT Id, Title, Description FROM Courses WHERE Id=@id", con);
        cmd.Parameters.AddWithValue("@id", id);
        await con.OpenAsync();
        using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Map(r) : null;
    }
    public async Task<int> CreateAsync(Course c) {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand("INSERT INTO Courses(Title, Description) OUTPUT INSERTED.Id VALUES(@t,@d)", con);
        cmd.Parameters.AddWithValue("@t", c.Title);
        cmd.Parameters.AddWithValue("@d", (object?)c.Description ?? DBNull.Value);
        await con.OpenAsync();
        return (int)(await cmd.ExecuteScalarAsync())!;
    }
    public async Task<bool> UpdateAsync(Course c) {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand("UPDATE Courses SET Title=@t, Description=@d WHERE Id=@id", con);
        cmd.Parameters.AddWithValue("@id", c.Id);
        cmd.Parameters.AddWithValue("@t", c.Title);
        cmd.Parameters.AddWithValue("@d", (object?)c.Description ?? DBNull.Value);
        await con.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
    public async Task<bool> DeleteAsync(int id) {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand("DELETE FROM Courses WHERE Id=@id", con);
        cmd.Parameters.AddWithValue("@id", id);
        await con.OpenAsync();
        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}

using Dapper;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;
namespace SLib23T1080025.DataLayer.Postgresql;
public class EmployeeRepository(DbHelper dbHelper) : IEmployeeRepository
{
    private const string SelectSql = """
        SELECT e."EmployeeId", e."FirstName", e."LastName", e."DateOfBirth", e."Email",
               e."Phone", e."Address", e."Password", e."IsWorking",
               COUNT(l."LoanId")::int AS "LoanCount"
        FROM "Employees" e
        LEFT JOIN "Loans" l ON l."EmployeeId" = e."EmployeeId"
        """;
    private static string? EscapeLike(string? value) => value?.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
    public async Task<EmployeeSearchResult> SearchAsync(string? keyword, bool? isWorking, int page, int pageSize)
    {
        page = Math.Max(1, page); pageSize = Math.Clamp(pageSize, 1, 100);
        var term = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim();
        var escaped = EscapeLike(term);
        const string where = """
            WHERE (@Keyword IS NULL
                   OR (e."LastName" || ' ' || e."FirstName") ILIKE '%' || @Escaped || '%' ESCAPE '\'
                   OR e."Email" ILIKE '%' || @Escaped || '%' ESCAPE '\'
                   OR COALESCE(e."Phone", '') ILIKE '%' || @Escaped || '%' ESCAPE '\')
              AND (@IsWorking IS NULL OR e."IsWorking" = @IsWorking)
            """;
        using var connection = dbHelper.GetConnection();
        var parameters = new { Keyword = term, Escaped = escaped, IsWorking = isWorking };
        var total = await connection.ExecuteScalarAsync<int>($$"""SELECT COUNT(1) FROM "Employees" e {{where}};""", parameters);
        var totalPages = total == 0 ? 1 : (int)Math.Ceiling((double)total / pageSize);
        page = Math.Min(page, totalPages);
        var items = (await connection.QueryAsync<EmployeeDTO>(
            $$"""{{SelectSql}} {{where}} GROUP BY e."EmployeeId" ORDER BY e."IsWorking" DESC, e."LastName", e."FirstName", e."EmployeeId" OFFSET @Offset LIMIT @PageSize;""",
            new { Keyword = term, Escaped = escaped, IsWorking = isWorking, Offset = (page - 1) * pageSize, PageSize = pageSize })).ToList();
        return new EmployeeSearchResult { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }
    public async Task<EmployeeDTO?> GetAsync(int id)
    {
        using var connection = dbHelper.GetConnection();
        return await connection.QueryFirstOrDefaultAsync<EmployeeDTO>($$"""{{SelectSql}} WHERE e."EmployeeId" = @Id GROUP BY e."EmployeeId";""", new { Id = id });
    }
    public async Task<EmployeeDTO?> GetByEmailAsync(string email)
    {
        using var connection = dbHelper.GetConnection();
        return await connection.QueryFirstOrDefaultAsync<EmployeeDTO>($$"""{{SelectSql}} WHERE LOWER(e."Email") = LOWER(@Email) GROUP BY e."EmployeeId";""", new { Email = email.Trim() });
    }
    public async Task<bool> EmailExistsAsync(string email, int? excludingEmployeeId)
    {
        using var connection = dbHelper.GetConnection();
        return await connection.ExecuteScalarAsync<bool>("""
            SELECT EXISTS(SELECT 1 FROM "Employees"
                          WHERE LOWER("Email") = LOWER(@Email)
                            AND (@ExcludingId IS NULL OR "EmployeeId" <> @ExcludingId));
            """, new { Email = email.Trim(), ExcludingId = excludingEmployeeId });
    }
    public async Task<int> AddAsync(Employee data)
    {
        using var connection = dbHelper.GetConnection();
        return await connection.ExecuteScalarAsync<int>("""
            INSERT INTO "Employees" ("FirstName","LastName","DateOfBirth","Email","Phone","Address","Password","IsWorking")
            VALUES (@FirstName,@LastName,@DateOfBirth,@Email,@Phone,@Address,@Password,@IsWorking)
            RETURNING "EmployeeId";
            """, data);
    }
    public async Task<bool> UpdateProfileAsync(Employee data)
    {
        using var connection = dbHelper.GetConnection();
        return await connection.ExecuteAsync("""
            UPDATE "Employees" SET "FirstName"=@FirstName, "LastName"=@LastName,
                "DateOfBirth"=@DateOfBirth, "Email"=@Email, "Phone"=@Phone,
                "Address"=@Address, "IsWorking"=@IsWorking
            WHERE "EmployeeId"=@EmployeeId;
            """, data) > 0;
    }
    public async Task<bool> UpdatePasswordHashAsync(int id, string passwordHash)
    {
        using var connection = dbHelper.GetConnection();
        return await connection.ExecuteAsync("""UPDATE "Employees" SET "Password"=@PasswordHash WHERE "EmployeeId"=@Id;""", new { Id = id, PasswordHash = passwordHash }) > 0;
    }
    public async Task<bool> SetWorkingAsync(int id, bool isWorking)
    {
        using var connection = dbHelper.GetConnection();
        return await connection.ExecuteAsync("""UPDATE "Employees" SET "IsWorking"=@IsWorking WHERE "EmployeeId"=@Id;""", new { Id = id, IsWorking = isWorking }) > 0;
    }
    public async Task<bool> IsUsedAsync(int id)
    {
        using var connection = dbHelper.GetConnection();
        return await connection.ExecuteScalarAsync<bool>("""SELECT EXISTS(SELECT 1 FROM "Loans" WHERE "EmployeeId"=@Id);""", new { Id = id });
    }
    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = dbHelper.GetConnection();
        return await connection.ExecuteAsync("""DELETE FROM "Employees" WHERE "EmployeeId"=@Id;""", new { Id = id }) > 0;
    }
}

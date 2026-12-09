using Dapper;
using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.SQLServer
{
    public class MemberRepository : BaseDAL, IMemberRepository
    {
        public MemberRepository() : base() { }
        public MemberRepository(string connectionString) : base(connectionString) { }

        public async Task<List<Member>> ListAsync()
        {
            using var conn = GetConnection();
            var result = await conn.QueryAsync<Member>("SELECT * FROM dbo.Members ORDER BY MemberId DESC;");
            return result.AsList();
        }

        public async Task<Member?> GetAsync(int id)
        {
            using var conn = GetConnection();
            return await conn.QueryFirstOrDefaultAsync<Member>("SELECT * FROM dbo.Members WHERE MemberId = @Id;", new { Id = id });
        }

        public async Task<int> AddAsync(Member data)
        {
            const string sql = @"
                INSERT INTO dbo.Members
                    (MemberCode, MemberTypeId, FullName, DateOfBirth, Gender, Email, Phone, Address, Organization, RegisteredAt, ExpiredAt, MemberStatus, Notes)
                VALUES
                    (@MemberCode, @MemberTypeId, @FullName, @DateOfBirth, @Gender, @Email, @Phone, @Address, @Organization, @RegisteredAt, @ExpiredAt, @MemberStatus, @Notes);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conn = GetConnection();
            return await conn.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Member data)
        {
            const string sql = @"
                UPDATE dbo.Members
                SET MemberCode = @MemberCode,
                    MemberTypeId = @MemberTypeId,
                    FullName = @FullName,
                    DateOfBirth = @DateOfBirth,
                    Gender = @Gender,
                    Email = @Email,
                    Phone = @Phone,
                    Address = @Address,
                    Organization = @Organization,
                    ExpiredAt = @ExpiredAt,
                    MemberStatus = @MemberStatus,
                    Notes = @Notes
                WHERE MemberId = @MemberId;";

            using var conn = GetConnection();
            return await conn.ExecuteAsync(sql, data) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = GetConnection();
            return await conn.ExecuteAsync("DELETE FROM dbo.Members WHERE MemberId = @Id;", new { Id = id }) > 0;
        }

        public async Task<bool> InUserAsync(int id)
        {
            using var conn = GetConnection();
            var count = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM dbo.Loans WHERE MemberId = @Id;", new { Id = id });
            return count > 0;
        }

        public Task<bool> InUseAsync(int id) => InUserAsync(id);

        public async Task<bool> MemberCodeExistsAsync(string memberCode, int? excludeMemberId = null)
        {
            const string sql = @"
                SELECT COUNT(1) FROM dbo.Members
                WHERE MemberCode = @MemberCode AND (@ExcludeId IS NULL OR MemberId <> @ExcludeId);";

            using var conn = GetConnection();
            return await conn.ExecuteScalarAsync<int>(sql, new { MemberCode = memberCode, ExcludeId = excludeMemberId }) > 0;
        }
    }
}

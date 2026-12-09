using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.DataLayer.Interfaces
{
    public interface IMemberRepository : ICommonRepository<Member>
    {
        Task<bool> MemberCodeExistsAsync(string memberCode, int? excludeMemberId = null);
    }
}

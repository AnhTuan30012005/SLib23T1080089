using SLib23T1080089.DataLayer.Interfaces;
using SLib23T1080089.Models.Entities;

namespace SLib23T1080089.BusinessLayer
{
    public class MemberService(IMemberRepository _memberRepository) : IMemberService
    {
        private static readonly HashSet<string> ValidGenders = ["Male", "Female", "Other"];
        private static readonly HashSet<string> ValidStatuses = ["Active", "Suspended", "Expired", "Closed"];

        public async Task<List<Member>> GetAllMembersAsync() => await _memberRepository.ListAsync() ?? [];

        public async Task<Member> GetMemberByIdAsync(int memberId)
        {
            if (memberId <= 0) throw new ArgumentException("Mã độc giả không hợp lệ.");
            return await _memberRepository.GetAsync(memberId)
                ?? throw new KeyNotFoundException($"Không tìm thấy độc giả mã #{memberId}.");
        }

        public async Task<int> AddMemberAsync(Member member)
        {
            ArgumentNullException.ThrowIfNull(member);
            member.RegisteredAt = DateTime.Now;
            await ValidateAndNormalizeAsync(member, null);

            var id = await _memberRepository.AddAsync(member);
            if (id <= 0) throw new InvalidOperationException("Thêm mới độc giả thất bại.");
            member.MemberId = id;
            return id;
        }

        public async Task<bool> UpdateMemberAsync(Member member)
        {
            ArgumentNullException.ThrowIfNull(member);
            if (member.MemberId <= 0) throw new ArgumentException("Mã độc giả không hợp lệ.");

            var existing = await _memberRepository.GetAsync(member.MemberId)
                ?? throw new KeyNotFoundException($"Không tìm thấy độc giả mã #{member.MemberId}.");

            member.RegisteredAt = existing.RegisteredAt;
            await ValidateAndNormalizeAsync(member, member.MemberId);
            return await _memberRepository.UpdateAsync(member);
        }

        public async Task<bool> DeleteMemberAsync(int memberId)
        {
            if (memberId <= 0) throw new ArgumentException("Mã độc giả không hợp lệ.");
            var existing = await _memberRepository.GetAsync(memberId)
                ?? throw new KeyNotFoundException($"Không tìm thấy độc giả mã #{memberId}.");

            if (await _memberRepository.InUseAsync(memberId))
                throw new InvalidOperationException($"Không thể xóa độc giả '{existing.FullName}' vì đã có lịch sử phiếu mượn sách. Hãy chuyển trạng thái thẻ sang Closed/Suspended.");

            return await _memberRepository.DeleteAsync(memberId);
        }

        private async Task ValidateAndNormalizeAsync(Member member, int? excludeId)
        {
            if (string.IsNullOrWhiteSpace(member.MemberCode))
                throw new ArgumentException("Mã thẻ độc giả không được để trống.");
            if (string.IsNullOrWhiteSpace(member.FullName))
                throw new ArgumentException("Họ tên độc giả không được để trống.");
            if (member.MemberTypeId <= 0)
                throw new ArgumentException("Vui lòng chọn loại độc giả.");

            member.MemberCode = member.MemberCode.Trim().ToUpperInvariant();
            member.FullName = member.FullName.Trim();
            if (member.MemberCode.Length > 30) throw new ArgumentException("Mã thẻ độc giả tối đa 30 ký tự.");
            if (member.FullName.Length > 200) throw new ArgumentException("Họ tên độc giả tối đa 200 ký tự.");

            if (await _memberRepository.MemberCodeExistsAsync(member.MemberCode, excludeId))
                throw new ArgumentException($"Mã thẻ độc giả '{member.MemberCode}' đã tồn tại.");

            member.Gender = string.IsNullOrWhiteSpace(member.Gender) || !ValidGenders.Contains(member.Gender) ? null : member.Gender;
            member.MemberStatus = ValidStatuses.Contains(member.MemberStatus) ? member.MemberStatus : "Active";
            member.Email = string.IsNullOrWhiteSpace(member.Email) ? null : member.Email.Trim();
            member.Phone = string.IsNullOrWhiteSpace(member.Phone) ? null : member.Phone.Trim();
            member.Address = string.IsNullOrWhiteSpace(member.Address) ? null : member.Address.Trim();
            member.Organization = string.IsNullOrWhiteSpace(member.Organization) ? null : member.Organization.Trim();
            member.Notes = string.IsNullOrWhiteSpace(member.Notes) ? null : member.Notes.Trim();

            if (member.DateOfBirth.HasValue && member.DateOfBirth.Value.Date > DateTime.Today)
                throw new ArgumentException("Ngày sinh không thể lớn hơn ngày hiện tại.");

            if (member.ExpiredAt.HasValue && member.ExpiredAt.Value.Date < member.RegisteredAt.Date)
                throw new ArgumentException($"Ngày hết hạn thẻ ({member.ExpiredAt.Value:dd/MM/yyyy}) không được trước ngày đăng ký ({member.RegisteredAt:dd/MM/yyyy}).");
        }
    }
}

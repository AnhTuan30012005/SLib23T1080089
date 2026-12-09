namespace SLib23T1080089.DataLayer.Interfaces
{
    /// <summary>
    /// Giao diện định nghĩa các phép xử lý dữ liệu chung kế thừa từ ICommonRepository.
    /// Đảm bảo tính tương thích và kế thừa linh hoạt cho tầng DAL.
    /// </summary>
    /// <typeparam name="T">Kiểu thực thể dữ liệu (POCO Entity)</typeparam>
    public interface ICommonDAL<T> : ICommonRepository<T> where T : class
    {
    }
}

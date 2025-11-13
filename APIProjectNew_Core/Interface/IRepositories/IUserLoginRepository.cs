using System.Data;

namespace APIProjectNew_Core.Interface.IRepositories
{
    public interface IUserLoginRepository
    {
        Task<DataTable> GetUserLogin(string Action, int id, string MobileNumber, string Username, string Usertype);
        Task<int> SaveUserDetails(string Action, int id, string MobileNumber, string Username, string Usertype);
    }
}

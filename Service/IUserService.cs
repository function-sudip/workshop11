using Workshop11.Common;
using Workshop11.Model;
namespace Workshop11.Service;


public interface IUserService
{
    Task<ServiceResult<List<UserDisplayModel>>> GetAllUsersAsync();
    Task<ServiceResult<UserDisplayModel>> GetUserByIdAsync(int id);
    Task<ServiceResult<UserDisplayModel>> AddUserAsync(UserViewModel viewModel);
    Task<ServiceResult<UserDisplayModel>> UpdateUserAsync(int id, UserViewModel viewModel);
    Task<ServiceResult<bool>> DeleteUserAsync(int id);
}
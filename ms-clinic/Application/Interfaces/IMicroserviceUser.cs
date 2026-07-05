using Application.DTOs;

namespace Application.Interfaces
{
    public interface IMicroserviceUser
    {
        Task<UserDetailResponse> GetUserById(int userId);
        Task<string> GetTokenAsync();
        Task CreateServiceAccountAsync(string email, string password, string role, int clinicId);
    }
}

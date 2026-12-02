using CmOutReachPortal.Application.Interfaces;
using CmOutReachPortal.Application.ViewModels;
using CmOutReachPortal.Domain.Interfaces;
using CmOutReachPortal.Domain.Models;

namespace CmOutReachPortal.Application.Services
{
    public class UserManagementService : IUserManagementService
    {
        private readonly IUserManagementRepository _UserManagement;

        public UserManagementService(IUserManagementRepository UserManagementRepository)
        {
            _UserManagement = UserManagementRepository;
        }

        public UserManagementViewModel GetUserData(int UserID)
        {
            
            return new UserManagementViewModel()
            {
                UserDetails = _UserManagement.GetUserData(UserID)
            };
        }

        public string AddUpdateUserDetails(AddUpdateUser addUpdateUser)
        {
            string result = string.Empty;
            result = _UserManagement.AddUpdateUserDetails(addUpdateUser);
            return result;
        }
    }
}

using CmOutReachPortal.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CmOutReachPortal.Domain.Interfaces
{
    public interface IUserManagementRepository
    {
        UserManagementData GetUserData(int UserID);
        string AddUpdateUserDetails(AddUpdateUser addUpdateUser);
    }
}

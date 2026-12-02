using CmOutReachPortal.Application.ViewModels;
using CmOutReachPortal.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CmOutReachPortal.Application.Interfaces
{
    public interface IUserManagementService
    {
        UserManagementViewModel GetUserData(int UserID);
        string AddUpdateUserDetails(AddUpdateUser addUpdateUser);
    }
}

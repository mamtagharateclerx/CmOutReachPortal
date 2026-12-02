using System;
using System.Collections.Generic;
using System.Text;

namespace CmOutReachPortal.Domain.Models
{
    public class UserManagementData
    {
        public List<UserManagement> UserManagementList { get; set; }
    }

    public class UserManagement
    {
        public int UserId { get; set; }
        public string LoginName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Roles { get; set; }
        public string RoleIds { get; set; }
        public string Status { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class AddUpdateUser
    {
        public int UserId { get; set; }
        public int AddedByUserId { get; set; }
        public string LoginName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Roles { get; set; }
        public string Status { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}

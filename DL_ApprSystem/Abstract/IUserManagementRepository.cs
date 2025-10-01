using DL_ApprSystem.Model;
using DL_ApprSystem.Model.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Abstract
{
    public interface IUserManagementRepository
    {
        string SaveUserDetails(UserDetail user);
        UserDetail LoginUserDetailCheck(string userID, string password);
        string ChangePassword(ChangePasswordViewModel cpvm);
        IEnumerable<RoleDetail> GetAllRoles();
       
    }
}

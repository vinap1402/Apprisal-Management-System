using DL_ApprSystem.Abstract;
using DL_ApprSystem.Model;
using DL_ApprSystem.Model.ViewModel;
using DL_ApprSystem.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL_ApprSystem
{
    public class UserManagementBusiness
    {
        IUserManagementRepository _repo = new UserManagementRepository();

        #region User Registration

        public string SaveUserDetailsBL(UserDetail userDetail)
        {
            string msg=string.Empty;
            try
            {
                if (userDetail==null)
                {
                    throw new Exception();
                    
                }
                msg = _repo.SaveUserDetails(userDetail);
                msg = "success"; // exit point
            }
            catch (Exception)
            {
                msg="failed"; //exit point
            }
            return msg;
        }

        public string UpdatePasswordForUserBL(ChangePasswordViewModel cpvm)
        {
            string msg = string.Empty;
            try
            {
                msg = _repo.ChangePassword(cpvm);
                msg = "success";
            }
            catch (Exception)
            {
                msg = "failed";
            }
            return msg;
        }

        public IEnumerable<RoleDetail> GetAllRoles()
        {
            return _repo.GetAllRoles();
        }

        #endregion

        #region Email

        #endregion

    }
}

using DL_ApprSystem.Abstract;
using DL_ApprSystem.Model;
using DL_ApprSystem.Model.ViewModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Repository
{
    public class UserManagementRepository : IUserManagementRepository
    {
        ContextApprSystem _context = new ContextApprSystem();

        #region User Registration
        public string SaveUserDetails(UserDetail user)
        {
            string msg = string.Empty;
            try
            {
                _context.userDetails.Add(user);
                _context.SaveChanges();

                msg = "success";
            }
            catch (Exception)
            {
                msg = "failed";
            }
            return msg;
        }

       

        public UserDetail GetUserDetailsByID(int id)
        {
            UserDetail user= new UserDetail();
            try
            {
                user=_context.userDetails.FirstOrDefault(uid=>uid.ID==id);
            }
            catch (Exception)
            {
                throw;
            }
            return user;
        }

        public UserDetail LoginUserDetailCheck(string userID,string password)
        {
            //UserDetail user= new UserDetail();

            UserDetail user = _context.userDetails.Include(u=>u.RoleDetail).FirstOrDefault(u=>u.UserID==userID && u.Password==password);

            return user;

            //return _context.userDetails
            //.FirstOrDefault(u => u.UserID == userID && u.Password == password && u.IsActive);
        }

        public string ChangePassword(ChangePasswordViewModel cpvm) {
            string msg = string.Empty;
            try
            {
                UserDetail ud = new UserDetail();
                ud=_context.userDetails.FirstOrDefault(u=>u.UserID== cpvm.UserID);
                if (ud!=null)
                {
                    ud.Password = cpvm.NewPassword;
                    ud.PasswordChangeDate = DateTime.Now;
                }
                _context.SaveChanges();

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
            return _context.roleDetails.ToList();
        }
        #endregion

        
    }
}
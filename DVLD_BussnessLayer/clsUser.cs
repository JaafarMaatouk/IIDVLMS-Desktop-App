using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using DVLD_DataAccessLayer;

namespace DVLD_BussnessLayer
{
    public class clsUser
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int UserID { set; get; }
        public int PersonID { set; get; }
        public clsPerson PersonInfo;
        public int RoleID { set; get; }
        public clsRole RoleInfo;
        public string UserName { set; get; }
        public string Password { set; get; }
        public bool IsActive { set; get; }

        public clsUser()
        {
            this.UserID = -1;
            this.PersonID = -1;
            this.RoleID = 2;
            this.UserName = "";
            this.Password = "";
            this.IsActive = true;
            Mode = enMode.AddNew;
        }

        private clsUser(int UserID, int PersonID, int RoleID, string Username, string Password, bool IsActive)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.PersonInfo = clsPerson.Find(PersonID);
            this.RoleID = RoleID;
            this.RoleInfo = clsRole.Find(RoleID);
            this.UserName = Username;
            this.Password = Password;
            this.IsActive = IsActive;
            Mode = enMode.Update;
        }

        public static string ComputeHash(string input)
        {
            if (string.IsNullOrEmpty(input))
                return "";

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));//  تحويل النص لبايتات بترميز يدعم اللغتين وبعدها بتحول النص لبايتات بطول 32 بايت
                StringBuilder sb = new StringBuilder();// هاد نص قابل للتعديل
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        private bool _AddNewUser()
        {
            string hashedPassword = ComputeHash(this.Password);
            this.UserID = clsUserData.AddNewUser(this.PersonID, this.RoleID, this.UserName, hashedPassword, this.IsActive);
            if (this.UserID != -1)
            {
                this.Password = hashedPassword;
                this.RoleInfo = clsRole.Find(this.RoleID);
            }
            return (this.UserID != -1);
        }

        private bool _UpdateUser()
        {
            // إذا لم يتم تغيير الباسورد المشفّر (طوله 64 محرفاً سداسي عشري) نبقيه كما هو، وإلا نشفّر الجديد
            string passwordToSave = (this.Password != null && this.Password.Length == 64)
                ? this.Password
                : ComputeHash(this.Password);

            bool updated = clsUserData.UpdateUser(this.UserID, this.PersonID, this.RoleID, this.UserName, passwordToSave, this.IsActive);
            if (updated)
            {
                this.Password = passwordToSave;
                this.RoleInfo = clsRole.Find(this.RoleID);
            }
            return updated;
        }

        public static clsUser FindByUserID(int UserID)
        {
            int PersonID = -1, RoleID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;

            if (clsUserData.GetUserInfoByUserID(UserID, ref PersonID, ref RoleID, ref UserName, ref Password, ref IsActive))
                return new clsUser(UserID, PersonID, RoleID, UserName, Password, IsActive);
            else
                return null;
        }

        public static clsUser FindByPersonID(int PersonID)
        {
            int UserID = -1, RoleID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;

            if (clsUserData.GetUserInfoByPersonID(PersonID, ref UserID, ref RoleID, ref UserName, ref Password, ref IsActive))
                return new clsUser(UserID, PersonID, RoleID, UserName, Password, IsActive);
            else
                return null;
        }

        public static clsUser FindByUsernameAndPassword(string UserName, string Password)
        {
            int UserID = -1, PersonID = -1, RoleID = -1;
            bool IsActive = false;
            string hashedPassword = ComputeHash(Password);

            if (clsUserData.GetUserInfoByUsernameAndPassword(UserName, hashedPassword, ref UserID, ref PersonID, ref RoleID, ref IsActive))
                return new clsUser(UserID, PersonID, RoleID, UserName, hashedPassword, IsActive);
            else
                return null;
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return _UpdateUser();
            }
            return false;
        }

        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }

        public static bool DeleteUser(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }

        public static bool isUserExist(int UserID)
        {
            return clsUserData.IsUserExist(UserID);
        }

        public static bool isUserExist(string UserName)
        {
            return clsUserData.IsUserExist(UserName);
        }

        public static bool isUserExistForPersonID(int PersonID)
        {
            return clsUserData.IsUserExistForPersonID(PersonID);
        }

        public bool ChangePassword(string NewPassword)
        {
            string hashedPassword = ComputeHash(NewPassword);
            if (clsUserData.ChangePassword(this.UserID, hashedPassword))
            {
                this.Password = hashedPassword;
                return true;
            }
            return false;
        }
    }
}
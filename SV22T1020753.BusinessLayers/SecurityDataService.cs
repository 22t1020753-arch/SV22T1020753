
using SV22T1020753.DataLayers.Interfaces;
using SV22T1020753.DataLayers.SQLServer;
using SV22T1020753.Models.Security;

namespace SV22T1020753.BusinessLayers
{
    /// <summary>
    /// Lớp cung cấp các chức năng liên quan đến bảo mật cho hệ thống
    /// </summary>
    public static class SecurityDataService
    {
        private static readonly IUserAccountRepository employeeDB;
        private static readonly IUserAccountRepository customerDB;

        /// <summary>
        /// Constructor
        /// </summary>
        static SecurityDataService()
        {
            employeeDB = new EmployeeAccountRepository(Configuration.connectionString);
            customerDB = new CustomerAccountRepository(Configuration.connectionString);
        }

        /// <summary>
        /// Kiểm tra đăng nhập
        /// </summary>
        public static async Task<UserAccount?>AuthorizeEmployeeAsync(string email, string password)
        {
            return await employeeDB.Authorize(email, password);
        }
        public static async Task<UserAccount?>AuthorizeCustomerAsync(string userName, string password)
        {
           
            // password = ToMD5(password);

            var user = await customerDB.Authorize(userName, password);
            if (user != null)
                return user;

            return null;
        }

        /// <summary>
        /// Đổi mật khẩu
        /// </summary>
        public static async Task<bool>ChangePasswordEmployeeAsync(string userName, string password)
        {
            var result = await employeeDB.ChangePassword(userName, password);
            if (result)
                return true;


            return result;
        }
        public static async Task<bool>ChangePasswordCustomerAsync(string userName, string password)
        {

            var result = await customerDB.ChangePassword(userName, password);
            if (result)
                return true;
            return result;
        }

    }
}
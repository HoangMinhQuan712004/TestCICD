using Misa.Web.API.Model;
using MISA.Web06.BL.Base;
using MISA.Web06.Common;
using MISA.Web06.DL.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MISA.Web06.BL.Services
{
    public class BLEmployee : BaseBL<Employee>
    {
        public BLEmployee(IBaseDL<Employee> baseDL) : base(baseDL)
        {
        }

        public async Task BeforeSave(Employee entity, bool isCreate)
        {
            // Example: Validate email format before saving
            if (!IsValidEmail(entity.Email))
            {
                throw new Exception(Resource1.Validation_InvalidEmailSimple);
            }
            
            await Task.CompletedTask;
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
        }
    }
}

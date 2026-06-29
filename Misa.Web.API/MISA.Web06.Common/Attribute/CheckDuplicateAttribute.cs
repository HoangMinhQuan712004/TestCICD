using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Web06.Common.Attribute
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class CheckDuplicateAttribute : System.Attribute
    {
    }
}

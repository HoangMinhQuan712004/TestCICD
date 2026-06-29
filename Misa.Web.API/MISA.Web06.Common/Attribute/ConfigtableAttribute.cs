using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MISA.Web06.Common.Attribute
{
    public class ConfigtableAttribute : System.Attribute
    {
            /// <summary>
            /// Thuoc tinh chua ten bang du lieu tuong ung voi model.
            /// </summary>
            public string TableName { get; set; }
    
            /// <summary>
            /// Khoi tao attribute voi ten bang du lieu.
            /// </summary>
            
            public ConfigtableAttribute(string tableName)
            {
                this.TableName = tableName;
        }
        
    }
}

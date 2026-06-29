using MISA.Web06.Common.Attribute;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MISA.Web06.Common.Extension
{
    public static class ExtensionUtility
    {
        public static string GetTableNameOnly(this Type type)
        {
            string tableName = ((ConfigtableAttribute)type.GetCustomAttributes(typeof(ConfigtableAttribute), true).FirstOrDefault()).TableName;
            return tableName;
        }
        public static string GetPrimaryKeyType(this Type type)
        {
            string primaryKeyName = string.Empty;
            PropertyInfo[] props = type.GetProperties();
            if (props != null)
            {
                var primaryKeyProp = props.SingleOrDefault(p => p.GetCustomAttributes(typeof(KeyAttribute), true) != null);

            }
            return primaryKeyName;
        }
        public static object Get(this Dictionary<string, object> dict, string key)
        {
            if (dict.ContainsKey(key))
            {
                return dict[key];
            }
            else
            {
                return null;
            }
        }
        public static Dictionary<string, object> ToDictionary(this object obj)
        {
            var dict = new Dictionary<string, object>();
            if (obj != null)
            {
                foreach (var prop in obj.GetType().GetProperties())
                {
                    dict[prop.Name] = prop.GetValue(obj);
                }
            }
            return dict;
        }
       
    }
}

using Petronas.Core.Common;
using Petronas.Core.Helpers.CustomAttributes;
using Petronas.Core.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Web;

namespace Petronas.Core.Helpers
{
    public static class CommonHelper
    {
        public static string GetAppSetting(string key)
        {
            var value = ConfigurationManager.AppSettings[key];
            if (string.IsNullOrEmpty(value)) return null;

            return value.Trim();
        }

        public static bool GetAppSettingBooleanValue(string key)
        {
            bool.TryParse(GetAppSetting(key), out var result);
            return result;
        }

        public static int GetAppSettingIntValue(string key)
        {
            int.TryParse(GetAppSetting(key), out var result);
            return result;
        }

        public static string GetHash(string input)
        {
            HashAlgorithm hashAlgorithm = new SHA256CryptoServiceProvider();

            byte[] byteValue = System.Text.Encoding.UTF8.GetBytes(input);

            byte[] byteHash = hashAlgorithm.ComputeHash(byteValue);

            return Convert.ToBase64String(byteHash);
        }

        public static string GetDescriptionFromEnumValue(Enum value)
        {
            DescriptionAttribute attribute = value.GetType()
                .GetField(value.ToString())
                .GetCustomAttributes(typeof(DescriptionAttribute), false)
                .SingleOrDefault() as DescriptionAttribute;
            return attribute == null ? value.ToString() : attribute.Description;
        }

        public static T GetEnumValueFromDescription<T>(string description)
        {
            var type = typeof(T);
            if (!type.IsEnum)
                throw new ArgumentException();
            FieldInfo[] fields = type.GetFields();
            var field = fields
                            .SelectMany(f => f.GetCustomAttributes(
                                typeof(DescriptionAttribute), false), (
                                    f, a) => new { Field = f, Att = a })
                            .SingleOrDefault(a => ((DescriptionAttribute)a.Att)
                                .Description == description);
            return field == null ? default(T) : (T)field.Field.GetRawConstantValue();
        }

        public static string GetServerUrl(Uri url)
        {
            if (url.Scheme == "http")
            {
                if (url.Port == 80)
                {
                    return url.Scheme + "://" + url.Host;
                }
                else
                {
                    return url.Scheme + "://" + url.Host + ":" + url.Port;
                }
            }
            else // https
            {
                if (url.Port == 443)
                {
                    return url.Scheme + "://" + url.Host;
                }
                else
                {
                    return url.Scheme + "://" + url.Host + ":" + url.Port;
                }
            }
        }

        public static string GetServerApiUrl()
        {
            var currentRequest = HttpContext.Current.Request;
            var serverUrl = GetServerUrl(currentRequest.Url);

            return (serverUrl + currentRequest.ApplicationPath).TrimEnd('/');
        }

        public static DataTable ConvertListToDataTable<T>(IEnumerable<T> inArray, Type attributeType = null)
        {
            var dt = new DataTable();

            Type type = typeof(T);

            PropertyInfo[] proInfo = type.GetProperties();
            if (attributeType != null)
                proInfo = proInfo.Where(d => d.GetCustomAttribute(attributeType, false) != null).ToArray();

            foreach (PropertyInfo pro in proInfo)
            {
                var col = new DataColumn();
                if (attributeType == typeof(ExcelHeaderAttribute))
                {
                    var attr = pro.GetCustomAttribute(typeof(ExcelHeaderAttribute), false) as ExcelHeaderAttribute;
                    if (attr != null && !string.IsNullOrEmpty(attr.HeaderName))
                    {
                        col.ColumnName = attr.HeaderName;
                        var dataType = Nullable.GetUnderlyingType(pro.PropertyType) ?? pro.PropertyType;
                        col.DataType = dataType == typeof(bool) ? typeof(string) : dataType;
                    }
                }
                if (string.IsNullOrEmpty(col.ColumnName))
                {
                    col.ColumnName = pro.Name;
                    col.DataType = Nullable.GetUnderlyingType(pro.PropertyType) ?? pro.PropertyType;
                }

                dt.Columns.Add(col);
            }

            foreach (object o in inArray)
            {
                DataRow r = dt.NewRow();
                for (int i = 0; i < proInfo.Length; i++)
                {
                    var value = o.GetType().InvokeMember(proInfo[i].Name, BindingFlags.GetProperty, null, o, null);
                    var dataType = Nullable.GetUnderlyingType(proInfo[i].PropertyType) ?? proInfo[i].PropertyType;
                    if (dataType == typeof(bool))
                        r[i] = value == null ? string.Empty : ((bool)value ? Constant.Common.Yes : Constant.Common.No);
                    else
                        r[i] = value ?? DBNull.Value;
                }

                dt.Rows.Add(r);
            }

            return dt;
        }

        public static DataTable ConvertListToDataTableWithPosition<T>(IEnumerable<T> inArray, Type attributeType = null)
        {
            var dt = new DataTable();

            Type type = typeof(T);

            PropertyInfo[] proInfo = type.GetProperties();
            if (attributeType != null)
                proInfo = proInfo.Where(d => d.GetCustomAttribute(attributeType, false) != null).ToArray();

            var columnList = new List<DataColumnWithOrder>();
            foreach (PropertyInfo pro in proInfo)
            {
                var col = new DataColumn();
                int order = 0;
                if (attributeType == typeof(ExcelHeaderAttribute))
                {
                    var attr = pro.GetCustomAttribute(typeof(ExcelHeaderAttribute), false) as ExcelHeaderAttribute;
                    if (attr != null && !string.IsNullOrEmpty(attr.HeaderName))
                    {
                        col.ColumnName = attr.HeaderName;
                        var dataType = Nullable.GetUnderlyingType(pro.PropertyType) ?? pro.PropertyType;
                        col.DataType = dataType == typeof(bool) ? typeof(string) : dataType;
                        order = attr.Order;
                    }
                }

                if (string.IsNullOrEmpty(col.ColumnName))
                {
                    col.ColumnName = pro.Name;
                    col.DataType = Nullable.GetUnderlyingType(pro.PropertyType) ?? pro.PropertyType;
                }

                columnList.Add(new DataColumnWithOrder
                {
                    Column = col,
                    PropertyName = pro.Name,
                    Order = order
                });
            }

            columnList = columnList.OrderBy(x => x.Order).ToList();
            foreach (var col in columnList)
            {
                dt.Columns.Add(col.Column);
            }

            foreach (object o in inArray)
            {
                DataRow r = dt.NewRow();
                for (int i = 0; i < proInfo.Length; i++)
                {
                    var value = o.GetType().InvokeMember(proInfo[i].Name, BindingFlags.GetProperty, null, o, null);
                    var dataType = Nullable.GetUnderlyingType(proInfo[i].PropertyType) ?? proInfo[i].PropertyType;

                    var colInfo = columnList.FirstOrDefault(x => x.PropertyName == proInfo[i].Name);
                    if (colInfo != null)
                    {
                        if (dataType == typeof(bool))
                            r[colInfo.Column] = value == null ? string.Empty : ((bool)value ? Constant.Common.Yes : Constant.Common.No);
                        else
                            r[colInfo.Column] = value ?? DBNull.Value;
                    }
                }

                dt.Rows.Add(r);
            }

            return dt;
        }
    }
}
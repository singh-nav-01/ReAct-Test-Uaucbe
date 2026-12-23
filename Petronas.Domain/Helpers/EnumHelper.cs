using Petronas.Core.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace Petronas.Domain.Helpers
{
    public static class EnumHelper
    {
        public static string GetEnumDescription(Enum value)
        {
            FieldInfo fi = value.GetType().GetField(value.ToString());

            DescriptionAttribute[] attributes =
                (DescriptionAttribute[])fi.GetCustomAttributes(
                    typeof(DescriptionAttribute),
                    false);

            if (attributes != null &&
                attributes.Length > 0)
                return attributes[0].Description;
            else
                return value.ToString();
        }

        public static List<BaseKeyValueViewModel> GetListEnumKeyValue(string enumType)
        {
            var type = GetEnumType(enumType);
            return GetListEnumKeyValue(type);
        }

        public static Type GetEnumType(string enumName)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var type = assembly.GetType(enumName);
                if (type == null)
                    continue;
                if (type.IsEnum)
                    return type;
            }
            return null;
        }

        public static List<BaseKeyValueViewModel> GetListEnumKeyValue<T>(this T e) where T : IConvertible
        {
            if (e is Enum)
            {
                Type type = e.GetType();
                return GetListEnumKeyValue(type);
            }

            return new List<BaseKeyValueViewModel>();
        }

        public static List<BaseKeyValueViewModel> GetListEnumKeyValue(Type type)
        {
            var result = new List<BaseKeyValueViewModel>();

            var enumValues = type.GetEnumValues();

            foreach (object value in enumValues)
            {
                // with our Type object we can get the information about    
                // the members of it    
                MemberInfo memberInfo =
                    type.GetMember(value.ToString()).First();

                // we can then attempt to retrieve the    
                // description attribute from the member info    
                var descriptionAttribute =
                    memberInfo.GetCustomAttribute<DescriptionAttribute>();

                // if we find the attribute we can access its values    
                if (descriptionAttribute != null)
                {
                    result.Add(new BaseKeyValueViewModel
                    {
                        Key = value,
                        Value = descriptionAttribute.Description
                    });
                }
                else
                {
                    result.Add(new BaseKeyValueViewModel
                    {
                        Key = value,
                        Value = value.ToString()
                    });
                }
            }

            return result.OrderBy(x => x.Key.ToString()).ToList();
        }
    }
}
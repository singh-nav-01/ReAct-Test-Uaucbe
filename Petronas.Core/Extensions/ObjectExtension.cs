using Newtonsoft.Json;
using System;
using System.Linq;
using System.Reflection;

namespace Petronas.Core.Extensions
{
    public static class ObjectExtensions
    {
        public static object GetStaticFieldValue(this object objSelf, string fieldName)
        {
            FieldInfo fieldInfo = objSelf.GetType().GetField(fieldName, BindingFlags.Static | BindingFlags.NonPublic);
            if (fieldInfo != null) return fieldInfo.GetValue(objSelf);
            return null;
        }

        public static object GetFieldValue(this object objSelf, string fieldName)
        {
            FieldInfo fieldInfo = objSelf.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            if (fieldInfo != null) return fieldInfo.GetValue(objSelf);
            return null;
        }

        public static void SetFieldValue(this object objSelf, string fieldName, object value)
        {
            FieldInfo fieldInfo = objSelf.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            if (fieldInfo != null) fieldInfo.SetValue(objSelf, value);
        }

        public static object GetPropertyValue(this object objSelf, string propertyName)
        {
            PropertyInfo propertyInfo = objSelf.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.GetProperty);
            if (propertyInfo != null) return propertyInfo.GetValue(objSelf);
            return null;
        }

        public static void SetPropertyValue(this object objSelf, string propertyName, object value)
        {
            PropertyInfo propertyInfo = objSelf.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.SetProperty);
            if (propertyInfo != null) propertyInfo.SetValue(objSelf, value);
        }

        public static object InvokeMethod(this object objSelf, string methodName, params object[] args)
        {
            MethodInfo methodInfo = objSelf.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
            if (methodInfo != null) return methodInfo.Invoke(objSelf, args);
            return null;
        }

        public static object InvokeMethod(this object objSelf, string methodName, Type[] types, params object[] args)
        {
            MethodInfo methodInfo = objSelf.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic, null, types, null);
            if (methodInfo != null) return methodInfo.Invoke(objSelf, args);
            return null;
        }

        public static void Copy<S, D>(this S src, D des)
        {
            var desPis = des.GetType().GetProperties().Where(p => p.CanWrite).ToList();
            var srcType = src.GetType();
            foreach (PropertyInfo desPro in desPis)
            {
                var srcPi = srcType.GetProperty(desPro.Name);
                if (srcPi != null && srcPi.CanRead)
                    desPro.SetValue(des, srcPi.GetValue(src, null), null);
            }
        }

        public static T Clone<T>(this T source)
        {
            var serialized = JsonConvert.SerializeObject(source);
            return JsonConvert.DeserializeObject<T>(serialized);
        }
    }
}

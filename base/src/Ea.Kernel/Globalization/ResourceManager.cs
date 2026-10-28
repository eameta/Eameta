// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Threading;
using Ea.Properties;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ResourceManager
    {
        /// <summary>
        /// 类型
        /// </summary>
        public const string PREFIX_TYPE = "Type_";

        /// <summary>
        /// 类型详情
        /// </summary>
        public const string PREFIX_TYPE_DETAIL = "TypeDetail_";

        /// <summary>
        /// 类型资源
        /// </summary>
        private const string PREFIX_TYPE_RES = "TypeRes_";

        /// <summary>
        /// 属性
        /// </summary>
        public const string PREFIX_PROPERTY = "Property_";

        /// <summary>
        /// 枚举
        /// </summary>
        private const string PREFIX_ENUM = "Enum_";

        private readonly Kernel kernel;
        private readonly Dictionary<Assembly, System.Resources.ResourceManager> resourceManagers = new Dictionary<Assembly, System.Resources.ResourceManager>(); 

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        internal ResourceManager(Kernel kernel)
        {
            this.kernel = kernel;

            foreach (IResourceManagerProvider provider in kernel.Extension.CreateInstances<IResourceManagerProvider>())
            {
                resourceManagers.Add(provider.GetType().Assembly, provider.Get());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="assembly"></param>
        /// <param name="name"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        private string NullSafeGetString(Assembly assembly, string name, CultureInfo culture)
        {
            System.Resources.ResourceManager resourceManager;
            if (resourceManagers.TryGetValue(assembly, out resourceManager))
            {
                return resourceManager.GetString(name, culture);
            }
            return null;
        }

        #region 类型文本

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public string GetString(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return RecursiveGetStringImpl(type, Thread.CurrentThread.CurrentUICulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="culture"> </param>
        /// <returns></returns>
        public string GetString(Type type, CultureInfo culture)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return RecursiveGetStringImpl(type, culture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        private string RecursiveGetStringImpl(Type type, CultureInfo culture)
        {
            try
            {
                Type current = type;
                Assembly assembly;
                while (current != null && kernel.Addin.Contains(assembly = current.Assembly))
                {
                    string result = NullSafeGetString(assembly, GetKey(type), culture);
                    if (result != null)
                    {
                        return result;
                    }
                    current = current.BaseType;
                }
                return null;
            }
            catch(Exception ex)
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Globalization_ResourceManager_RecursiveGetString_Error, type, culture), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public string GetDetail(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return RecursiveGetDetailImpl(type, Thread.CurrentThread.CurrentUICulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="culture"> </param>
        /// <returns></returns>
        public string GetDetail(Type type, CultureInfo culture)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return RecursiveGetDetailImpl(type, culture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        private string RecursiveGetDetailImpl(Type type, CultureInfo culture)
        {
            try
            {
                Type current = type;
                Assembly assembly;
                while (current != null && kernel.Addin.Contains(assembly = current.Assembly))
                {
                    string result = NullSafeGetString(assembly, GetDetailKey(type), culture);
                    if (result != null)
                    {
                        return result;
                    }
                    current = current.BaseType;
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Globalization_ResourceManager_RecursiveGetString_Error, type, culture), ex);
            }
        }

        #endregion

        #region 属性文本

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public string GetPropertyString(Type type, string propertyName)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return GetPropertyStringImpl(type, propertyName, null, Thread.CurrentThread.CurrentUICulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="propertyName"></param>
        /// <param name="culture"> </param>
        /// <returns></returns>
        public string GetPropertyString(Type type, string propertyName, CultureInfo culture)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return GetPropertyStringImpl(type, propertyName, null, culture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public string GetPropertyString<T>(string propertyName)
        {
            ArgumentValidation.CheckEmpty(nameof(propertyName), propertyName);
            return GetPropertyStringImpl(typeof(T), propertyName, null, Thread.CurrentThread.CurrentUICulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public string GetPropertyComment(Type type, string propertyName)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return GetPropertyStringImpl(type, propertyName, string.Empty, Thread.CurrentThread.CurrentUICulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="propertyName"></param>
        /// <param name="culture"> </param>
        /// <returns></returns>
        public string GetPropertyComment(Type type, string propertyName, CultureInfo culture)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return GetPropertyStringImpl(type, propertyName, string.Empty, culture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="propertyName"></param>
        /// <param name="resName"></param>
        /// <returns></returns>
        public string GetPropertyRes(Type type, string propertyName, string resName)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return GetPropertyStringImpl(type, propertyName, resName, Thread.CurrentThread.CurrentUICulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="propertyName"></param>
        /// <param name="resName"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public string GetPropertyRes(Type type, string propertyName, string resName, CultureInfo culture)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return GetPropertyStringImpl(type, propertyName, resName, culture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="propertyName"></param>
        /// <param name="resName"></param>
        /// <param name="culture"> </param>
        /// <returns></returns>
        private string GetPropertyStringImpl(Type type, string propertyName, string resName, CultureInfo culture)
        {
            string text = RecursiveGetPropertyString(type, propertyName, resName, culture);
            if (text != null)
            {
                return text;
            }

            if (!type.IsInterface)
            {
                foreach (Type interfaceType in type.GetInterfaces())
                {
                    text = GetPropertyStringImpl(interfaceType, propertyName, resName, culture);
                    if (text != null)
                    {
                        return text;
                    }
                }
            }

            // 按通用名称处理
            return NullSafeGetString(type.Assembly, GetEnumKey(typeof(UsualText), propertyName) + (resName == null ? String.Empty : "_" + resName), culture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="propertyName"></param>
        /// <param name="isComment"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        private string RecursiveGetPropertyString(Type type, string propertyName, string resName, CultureInfo culture)
        {
            Type current = type;
            Assembly assembly;
            while (current != null && kernel.Addin.Contains(assembly = current.Assembly))
            {
                string result = NullSafeGetString(assembly, GetPropertyKey(current, propertyName, resName), culture);
                if (result != null)
                {
                    return result;
                }
                current = current.BaseType;
            }
            return null;
        }

        #endregion

        #region 类型资源文本

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="localName"></param>
        /// <returns></returns>
        public string GetString(Type type, string localName)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return RecursiveGetStringImpl(type, localName, Thread.CurrentThread.CurrentUICulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="localName"></param>
        /// <param name="culture"> </param>
        /// <returns></returns>
        public string GetString(Type type, string localName, CultureInfo culture)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return RecursiveGetStringImpl(type, localName, culture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public string GetString(Assembly assembly, string name)
        {
            ArgumentValidation.CheckNull(nameof(assembly), assembly);
            ArgumentValidation.CheckNull(nameof(name), name);
            return RecursiveGetStringImpl(assembly, name, Thread.CurrentThread.CurrentUICulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="name"></param>
        /// <param name="culture"> </param>
        /// <returns></returns>
        public string GetString(Assembly assembly, string name, CultureInfo culture)
        {
            ArgumentValidation.CheckNull(nameof(assembly), assembly);
            ArgumentValidation.CheckNull(nameof(name), name);
            ArgumentValidation.CheckNull(nameof(culture), culture);
            return RecursiveGetStringImpl(assembly, name, culture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="localName"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        private string RecursiveGetStringImpl(Type type, string localName, CultureInfo culture)
        {
            Type current = type;
            Assembly assembly;
            while(current != null && kernel.Addin.Contains(assembly = current.Assembly))
            {
                string result = NullSafeGetString(assembly, GetKey(current, localName), culture);
                if (result != null)
                {
                    return result;
                }
                current = current.BaseType;
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="assembly"></param>
        /// <param name="name"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        private string RecursiveGetStringImpl(Assembly assembly, string name, CultureInfo culture)
        {
            return NullSafeGetString(assembly, name, culture);
        }

        #endregion

        #region 获取类型或枚举

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public string GetString(object value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            return GetStringImpl(value, Thread.CurrentThread.CurrentUICulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public string GetString(object value, CultureInfo culture)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            return GetStringImpl(value, culture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        private string GetStringImpl(object value, CultureInfo culture)
        {
            Type type = value as Type;
            if (type != null)
            {
                return RecursiveGetStringImpl(type, culture);
            }

            // 处理为枚举
            type = value.GetType();
            if (type.IsEnum)
            {
                if (type.GetCustomAttributes(typeof(FlagsAttribute), false).Length > 0)
                {
                    // 位枚举
                    List<object> singleValueList = EnumUtil.Split(value);
                    List<string> texts = new List<string>(singleValueList.Count);
                    foreach (object singleValue in singleValueList)
                    {
                        texts.Add(NullSafeGetString(type.Assembly, GetKey(type, singleValue), culture) ?? singleValue.ToString());
                    }
                    if (singleValueList.Count == 0)
                    {
                        // 仅有一个零值的位枚举的情况
                        return NullSafeGetString(type.Assembly, GetKey(type, value), culture);
                    }
                    else
                    {
                        return CUtil.Join(texts, Formatter.COMMA_SPACE);
                    }
                }
                else
                {
                    return NullSafeGetString(type.Assembly, GetKey(type, value), culture);
                }
            }

            throw new NotSupportedException($"{value.GetType().Name} {value.ToString()}");
        }

        #endregion

        #region 枚举相关资源文本

        /// <summary>
        /// 枚举相关资源文本
        /// </summary>
        /// <param name="enumValue"></param>
        /// <param name="resName"></param>
        /// <returns></returns>
        public string GetEnumRes(object enumValue, string resName)
        {
            return GetEnumRes(enumValue, resName, CultureInfo.CurrentUICulture);
        }

        /// <summary>
        /// 枚举相关资源文本
        /// </summary>
        /// <param name="enumValue"></param>
        /// <param name="resName"></param>
        /// <returns></returns>
        public string GetEnumRes(object enumValue, string resName, CultureInfo culture)
        {
            Type enumType = enumValue.GetType();
            return NullSafeGetString(enumType.Assembly, string.Concat(GetKey(enumType, enumValue), "_", resName), culture);
        }

        #endregion

        #region 帮助类

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private static string GetKey(Type type)
        {
            Debug.Assert(type.FullName != null);
            return string.Concat(PREFIX_TYPE, GetDashedTypeFullName(type));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="localName"></param>
        /// <returns></returns>
        private static string GetKey(Type type, string localName)
        {
            Debug.Assert(type.FullName != null);
            return string.Concat(PREFIX_TYPE_RES, GetDashedTypeFullName(type), "_", localName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private static string GetDetailKey(Type type)
        {
            Debug.Assert(type.FullName != null);
            return string.Concat(PREFIX_TYPE_DETAIL, GetDashedTypeFullName(type));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="propertyName"></param>
        /// <param name="resName"></param>
        /// <returns></returns>
        private static string GetPropertyKey(Type type, string propertyName, string resName)
        {
            Debug.Assert(type.FullName != null);
            return string.Concat(PREFIX_PROPERTY, GetDashedTypeFullName(type), "_", propertyName, resName == null ? string.Empty : "_" + resName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumType"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private static string GetKey(Type enumType, object value)
        {
            Debug.Assert(enumType.FullName != null);
            return string.Concat(PREFIX_ENUM, GetDashedTypeFullName(enumType), "_", value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumType"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        private static string GetEnumKey(Type enumType, string name)
        {
            Debug.Assert(enumType.FullName != null);
            return string.Concat(PREFIX_ENUM, GetDashedTypeFullName(enumType), "_", name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private static string GetDashedTypeFullName(Type type)
        {
            string fullName = type.IsGenericType ? type.GetGenericTypeDefinition().FullName : type.FullName;
            if(type.IsGenericType)
            {
                fullName = type.GetGenericTypeDefinition().FullName;
                // 泛型类全名的格式与普通类不同，如：Ea.Data.Tree`1，所以需要去掉`后的字符，然后补上_G
                fullName = string.Concat(fullName.Substring(0, fullName.LastIndexOf('`')), "_G");
            }
            return fullName.Replace("_", "__").Replace('.', '_');
        }

        #endregion
    }
}

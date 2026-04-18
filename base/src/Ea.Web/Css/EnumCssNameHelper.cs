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
using System.Reflection;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Web.Properties;

namespace Ea.Web.Css
{
    /// <summary>
    /// 内嵌样式名（枚举型）帮助器
    /// </summary>
    internal sealed class EnumCssNameHelper
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly Dictionary<Comb, EnumCssName> idDictionary = new Dictionary<Comb, EnumCssName>();
        private readonly Dictionary<object, EnumCssName> valueDictionary = new Dictionary<object, EnumCssName>();
        // 可通过元数据自定义的样式名集合
        private readonly Dictionary<Type, List<EnumCssName>> metables = new Dictionary<Type, List<EnumCssName>>();
        //
        private readonly Dictionary<Type, IList<EnumCssName>> groups = new Dictionary<Type, IList<EnumCssName>>();

        /// <summary>
        /// 内嵌样式名（枚举型）帮助器
        /// </summary>
        /// <param name="kernel"></param>
        internal EnumCssNameHelper(Kernel kernel)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
#endif

            Expression expression = ExtensionExpression.AttributeEnum(typeof (EnumCssGroupAttribute), false);
            uint index= 0;
            foreach (Type groupType in kernel.Extension.Get(expression).Types)
            {
                List<EnumCssName> enumCssNamesOfGroup = new List<EnumCssName>();
                foreach (FieldInfo fieldInfo in groupType.GetFields())
                {
                    object[] attrs = fieldInfo.GetCustomAttributes(typeof (EnumCssNameAttribute), false);
                    if (attrs.Length != 1)
                    {
                        continue;
                    }

                    EnumCssNameAttribute nameAttr = (EnumCssNameAttribute) attrs[0];
                    try
                    {
                        EnumCssName cssName;
                        object value = Enum.Parse(groupType, fieldInfo.Name);
                        if (nameAttr.CssType == EnumCssType.Meta)
                        {
                            Comb nameId = Plain.DeserializeComb(nameAttr.CombString);
                            if (string.IsNullOrEmpty(nameAttr.FixedName))
                            {
                                cssName = new EnumCssName(groupType, nameId, value, index++);
                            }
                            else
                            {
                                cssName = new EnumCssName(groupType, nameId, value, 0, nameAttr.FixedName);
                            }
                            idDictionary.Add(cssName.Id, cssName);

                            // 注册到可通过元数据自定义样式名称集合字典
                            List<EnumCssName> cssNames;
                            if (!metables.TryGetValue(groupType, out cssNames))
                            {
                                metables.Add(groupType, cssNames = new List<EnumCssName>());
                            }
                            cssNames.Add(cssName);
                        }
                        else
                        {
                            cssName = new EnumCssName(groupType, nameAttr.CssName, value);
                        }

                        valueDictionary.Add(cssName.Value, cssName);
                        enumCssNamesOfGroup.Add(cssName);
                    }
                    catch(Exception ex)
                    {
                        // 样式很重要，所以尽量不抛出异常
                        Logger.Error(String.Format(Resources.Ex_Ea_Web_Css_EnumCssNameManager_EnumCssNameParseFailed, groupType, fieldInfo), ex);
                        continue;
                    }
                }
                groups.Add(groupType, enumCssNamesOfGroup.AsReadOnly());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal ICollection<EnumCssName> GetAll()
        {
            return valueDictionary.Values;
        }

        /// <summary>
        /// 获取所有可通过元数据自定义的枚举类型
        /// </summary>
        /// <returns></returns>
        public ICollection<Type> GetMetableTypes()
        {
            return metables.Keys;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupType"></param>
        /// <returns></returns>
        public IList<EnumCssName> GetMetableCssNames(Type groupType)
        {
            List<EnumCssName> cssNames;
            if(metables.TryGetValue(groupType, out cssNames))
            {
                return cssNames.AsReadOnly();
            }

            return new List<EnumCssName>().AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupType"></param>
        /// <returns></returns>
        public IList<EnumCssName> GetByGroup(Type groupType)
        {
            ArgumentValidation.CheckNull(nameof(groupType), groupType);
            return groups[groupType];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cssName"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out EnumCssName cssName)
        {
            return idDictionary.TryGetValue(id, out cssName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public EnumCssName Get(Comb id)
        {
            return idDictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="cssName"></param>
        /// <returns></returns>
        public bool TryGetByValue(object value, out EnumCssName cssName)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            return valueDictionary.TryGetValue(value, out cssName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public EnumCssName GetByValue(object value)
        {
            ArgumentValidation.CheckNull(nameof(value), value);
            return valueDictionary[value];
        }
    }
}

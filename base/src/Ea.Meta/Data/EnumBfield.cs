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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Extensive;
using Ea.UI;
using Ea.ValueRanging;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Other)]
    [BfieldDataTypes(typeof(Int32Type))]
    [XmlSerializable]
    [GuidAttribute("96d77403-2897-4a74-b0de-0492a09dbe06")] //0374d7969728744ab0de0492a09dbe06
    public sealed class EnumBfield : AbstractFieldBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public EnumBfield()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="entityFieldName"></param>
        public EnumBfield(string name, string entityFieldName)
        {
            Name = name;
            EntityFieldName = entityFieldName;
        }

        /// <summary>
        /// 
        /// </summary>
        [TypeValueRange(null, typeof(EnumTypesGetter))]
        public Type EnumType
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override TextAlign DefaultTextAlign
        {
            get { return TextAlign.Center; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, object value, string formatString)
        {
            object enumValue = Enum.ToObject(EnumType, value);
            return runningContext.GetString(enumValue) ?? enumValue.ToString();
        }

        /// <summary>
        /// 获取值在设计器中的友好文本（枚举成员的显示名）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <returns>无法翻译时返回 null，由调用方按原值显示</returns>
        public override string GetValueDisplayText(IRunningContext runningContext, object value)
        {
            // 枚举类型可能尚未配置（设计期新建字段），此时不做翻译
            if (EnumType == null || !(value is int int32Value))
            {
                return null;
            }
            return runningContext.GetString(Enum.ToObject(EnumType, int32Value));
        }

        #region 静态帮助方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static List<Type> GetEnumTypes(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            Expression expression = Expression.And(new TypeIsPublicExpression(),
                                                                new TypeIsEnumExpression(),
                                                                new TypeAttributeExpression(typeof (EnumBfieldAttribute), false));

            // 直接特征声明的枚举
            List<Type> types = new List<Type>(kernel.Extension.Get(expression).Types);
            // 采用提供器声明的枚举
            foreach(IEnumBfieldEnumProvider provider in kernel.Extension.CreateInstances<IEnumBfieldEnumProvider>())
            {
                types.Add(provider.GetEnumType());
            }

            types = CUtil.Unique(types);
            types.Sort(delegate(Type type1, Type type2)
                              {
                                  return String.Compare(kernel.Resource.GetString(type1) ?? type1.FullName,
                                                                kernel.Resource.GetString(type2) ?? type1.FullName, true, CultureInfo.CurrentCulture);
                              });
            return types;
        }


        /// <summary>
        /// 
        /// </summary>
        private sealed class EnumTypesGetter : ITypeValueRangeTypeGetter
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <returns></returns>
            public ICollection<Type> Get(IRunningContext runningContext)
            {
                return GetEnumTypes(runningContext.Kernel);
            }
        }


        #endregion
    }
}

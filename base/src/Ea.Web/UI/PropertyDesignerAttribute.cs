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
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 属性设计器特征描述，用于为属性特殊指定设计器（通过Key来实现）
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public sealed class PropertyDesignerAttribute: Attribute
    {
        /// <summary>
        /// 
        /// </summary>
        public Type DeclaringType
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type DataType2
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type DataType3
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public object Data1
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public object Data2
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public object Data3
        {
            get;
            set;
        }

        /// <summary>
        /// 立即保存，比如有其它属性需要保存后开启或关闭
        /// </summary>
        public bool InstantSaving
        {
            get;
            set;
        }

        /// <summary>
        /// 动态判断是否忽略的接口实现类，实现接口<see cref="IControlPropertyIgnoreDynamicPredict"/>。
        /// </summary>
        public Type IgnoreDynamicPredict
        {
            get;
            set;
        }

        /// <summary>
        /// 占位文字
        /// </summary>
        public string PlaceHolder
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int[] Int32Usuals
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Int32LowerLimit
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Int32UpperLimit
        {
            get;
            set;
        }
    }
}

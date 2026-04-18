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

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 数据控件描述
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public sealed class DataControlDescriptionAttribute: Attribute
    {
        private readonly DataControlTargets targets;
        private readonly Type bfieldType;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targets"></param>
        /// <param name="bfieldType"></param>
        public DataControlDescriptionAttribute(DataControlTargets targets, Type bfieldType)
        {
            this.targets = targets;
            this.bfieldType = bfieldType;
        }

        /// <summary>
        /// 目标
        /// </summary>
        public DataControlTargets Targets
        {
            get { return targets; }
        }

        /// <summary>
        /// 业务元素类型
        /// </summary>
        public Type BfieldType
        {
            get { return bfieldType; }
        }

        /// <summary>
        /// 是否是缺省控件
        /// </summary>
        public bool IsDefault
        {
            get;
            set;
        }

        /// <summary>
        /// 匹配器类型，匹配器应实现接口<see cref="IDataControlFilter"/>
        /// </summary>
        public Type FilterType
        {
            get;
            set;
        }
    }
}

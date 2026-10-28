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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Spec
{
    /// <summary>
    /// 
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class BentityDescriptionAttribute: Attribute
    {
        /// <summary>
        /// 实体表标签
        /// </summary>
        public string[] EntityTags
        {
            get;
            set;
        }

        /// <summary>
        /// 标志字段名属性的名称
        /// </summary>
        public string TokenBfield
        {
            get;
            set;
        }

        /// <summary>
        /// 流水号字段名属性的名称
        /// </summary>
        public string RunningNumberBfield
        {
            get;
            set;
        }

        /// <summary>
        /// 唯一约束字段名属性的名称集合
        /// </summary>
        public string[] UniqueBfields
        {
            get;
            set;
        }

        /// <summary>
        /// 标记删除字段名属性的名称
        /// </summary>
        public string DeleteFlagBfield
        {
            get;
            set;
        }
    }
}

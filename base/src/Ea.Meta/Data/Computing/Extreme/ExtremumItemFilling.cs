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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Filling;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Computing.Extreme
{
    /// <summary>
    /// 极值项补充装填
    /// </summary>
    /// <remarks>
    /// 用产生极值的那条来源数据装填目标数据的其它字段，
    /// 例如在客户上记录最近成交订单的日期时，同时记录该订单的业务员和订单Id
    /// </remarks>
    [XmlSerializable]
    [GuidAttribute("8e6a7e03-8f53-4c14-a7d2-5b0e6d7c9a41")] //037e6a8e538f144ca7d25b0e6d7c9a41
    public sealed class ExtremumItemFilling : BentityFilling
    {
        /// <summary>
        /// 所属极值项
        /// </summary>
        [XmlIgnore]
        public ExtremumItem Parent
        {
            get { return (ExtremumItem)ParentModel; }
            internal set { SetParentMetaModel(value); }
        }

        /// <summary>
        /// 装填目标表（即极值联动的目标表）
        /// </summary>
        [XmlIgnore]
        public override Bentity TargetBentity
        {
            get { return Parent.Parent.TargetBentity; }
        }

        /// <summary>
        /// 装填目标数据项名（即极值联动的目标数据项名）
        /// </summary>
        public override string TargetSourcePrefix => Parent.Parent.TargetSourcePrefix;

        /// <summary>
        /// 默认的来源数据项名（即极值联动的来源数据项名）
        /// </summary>
        public override string DefaultSourceSourcePrefix
        {
            get { return Parent.Parent.SourceSourcePrefix; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(ExtremumItem.Filling));
        }
    }
}

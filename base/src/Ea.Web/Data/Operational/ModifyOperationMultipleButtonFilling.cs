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
using Ea.Data;
using Ea.Data.Filling;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Web.Data.Operational
{
    /// <summary>
    /// 多次修改按钮的预装填
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("973e9b03-7afd-45f4-89cc-c61620b67c57")] //039b3e97fd7af44589ccc61620b67c57
    public sealed class ModifyOperationMultipleButtonFilling : BentityFilling
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public ModifyOperationMultipleButton Parent
        {
            get { return (ModifyOperationMultipleButton)ParentModel; }
            internal set { SetParentMetaModel(value); }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override Bentity TargetBentity
        {
            get { return Parent.Bentity; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => Parent.FillingExpressionResource;

        /// <summary>
        /// 
        /// </summary>
        public override string TargetSourcePrefix => Parent.FillingTargetSourcePrefix;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(ModifyOperationMultipleButton.Filling));
        }
    }
}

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
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Other, IsExclusive = true)]
    [XmlSerializable]
    [GuidAttribute("98d77403-601e-434b-829b-c28aa0ea4616")] //0374d7981e604b43829bc28aa0ea4616
    public sealed class IntIdBfield : AbstractInt32Bfield
    {
        /// <summary>
        /// 
        /// </summary>
        public IntIdBfield()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="entityFieldName"></param>
        public IntIdBfield(string name, string entityFieldName)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            ArgumentValidation.CheckNull(nameof(entityFieldName), entityFieldName);
            Name = name;
            EntityFieldName = entityFieldName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="data"></param>
        /// <param name="initials"></param>
        protected override void FillInitialValue(IRunningContext runningContext, ExpressionContext expressionContext, Edata data, IDataIsland initials = null)
        {
            base.FillInitialValue(runningContext, expressionContext, data);
            data[EntityFieldName] = Inquiry.GetMaxIntId(runningContext, Parent.Entity) + 1;
        }
    }
}

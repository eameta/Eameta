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
using Ea.UI;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 多选字典
    /// </summary>
    [Bfield(BfieldCategory.Child)]
    [XmlSerializable]
    [GuidAttribute("3d2b7003-ce28-495b-9da8-a1f34b773f7b")] //03702b3d28ce5b499da8a1f34b773f7b
    public sealed class MultiIntCiteBfield : AbstractSimpleChildBfield
    {
        /// <summary>
        /// 字典字段名（在子表上）
        /// </summary>
        public string IntCiteBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public IntCiteBfield IntCiteBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        public override void PostInitialize(IRunningContext runningContext, BentityConfigurator configurator)
        {
            base.PostInitialize(runningContext, configurator);
            IntCiteBfield = ChildBentity.Fields.Get<IntCiteBfield>(IntCiteBfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, Edata data, string formatString)
        {
            List<Edata> subtables = EntityChild.NegativeJoinSequence.Inquiry(runningContext.Actuator<IDao>(), data, null);
            return CUtil.Join(subtables, Formatter.COMMA_SPACE, d => IntIdUtil.NullSafeGetInternal(runningContext, IntCiteBfield.EntityIntCite.TargetEntityName, d.GetInt32(IntCiteBfield.EntityIntCite.LocalIdFieldName)).GetToken(runningContext.Kernel) );
        }
    }
}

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
    /// 
    /// </summary>
    [Bfield(BfieldCategory.Child)]
    [XmlSerializable]
    [GuidAttribute("e4ec9303-7002-4f73-9293-5439458f1681")] //0393ece40270734f92935439458f1681
    public sealed class MultiBiciteBfield : AbstractSimpleChildBfield
    {
        /// <summary>
        /// 引用多表字段名（在子表上）
        /// </summary>
        public string BiciteBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public BiciteBfield BiciteBfield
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

            BiciteBfield = ChildBentity.Fields.Get<BiciteBfield>(BiciteBfieldName);
        }
    }
}

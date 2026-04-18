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
using Ea.UI;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 多选文本
    /// </summary>
    [Bfield(BfieldCategory.Child)]
    [XmlSerializable]
    [GuidAttribute("50c99b03-efce-4d83-889c-605c7e650c0a")] //039bc950ceef834d889c605c7e650c0a
    public sealed class MultiTextBfield : AbstractSimpleChildBfield
    {
        /// <summary>
        /// 文本字段名（在子表上）
        /// </summary>
        public string TextBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public TextBfield TextBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 项数上限
        /// </summary>
        [XmlIgnoreValue(0)]
        public int MaxLimit
        {
            get;
            set;
        }

        /// <summary>
        /// 项数下限
        /// </summary>
        [XmlIgnoreValue(0)]
        public int MinLimit
        {
            get;
            set;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        public override void PostInitialize(IRunningContext runningContext, BentityConfigurator configurator)
        {
            base.PostInitialize(runningContext, configurator);
            TextBfield = ChildBentity.Fields.Get<TextBfield>(TextBfieldName);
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
            List<Edata> subtables = EntityChild.NegativeJoinSequence.Inquiry(runningContext.Actuator<IDao>(), data, Order.Asc(TextBfield.EntityField.ToExpression()).ToOrders());
            return CUtil.Join(subtables, Formatter.COMMA_SPACE, d => d.GetString(TextBfield.Name) );
        }
    }
}

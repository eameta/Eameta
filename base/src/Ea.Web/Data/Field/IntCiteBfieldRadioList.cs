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
using Ea.Net;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(IntCiteBfield))]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Cite))]
    [XmlSerializable]
    [GuidAttribute("6fc88803-def1-472d-ab3b-119b67836c33")] //0388c86ff1de2d47ab3b119b67836c33
    public sealed class IntCiteBfieldRadioList : RadioList<int>, IBfieldControl, INamingContainer, IFormControl
    {
        private IntCiteBfield bfield;

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string BfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 数据名（可以是数据项标识，也可以是全局名称）
        /// </summary>
        [PropertyDesigner]
        [XmlIgnoreValue("")]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        private IntCiteBfield Bfield
        {
            get { return bfield ??= (IntCiteBfield)GetBentity(EntityName).Get(BfieldName); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        protected override int GetInitialValue(DataContext parent, DataContext current)
        {
            Edata hostData = DataContext.Get<Edata>(DataName);
            return hostData.GetInt32(Bfield.EntityIntCite.LocalIdFieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Edata data = DataContext.Get<Edata>(DataName);
            BfieldRuntimeAccess runtimeAccess = DataContext.Get<BentityRuntimeAccess>(DataName).EnsureGet(RunningContext, Bfield.Name, data);
            if (runtimeAccess.IsNone())
            {
                Visible = false;
                return;
            }

            bool readOnly = runtimeAccess.IsReadOnly();
            HtmlInputRadio firstRadio = null;
            foreach (Edata intIdData in Bfield.GetAll(RunningContext))
            {
                HtmlInputRadio radio = new HtmlInputRadio();
                radio.SetValue(Kernel.Plain.Serialize(intIdData.IntId));
                radio.SetEnableDefaultCssName(false);
                radio.IsShowClientId = true;
                // 输出数据岛联动所需的属性
                radio.AddAttribute(HtmlAttribute.DataEntity, Plain.Serialize(data.EntitySn));
                radio.AddAttribute(HtmlAttribute.DataId, Plain.Serialize(data.Id));
                radio.AddAttribute(HtmlAttribute.DataField, Bfield.EntityIntCite.LocalIdFieldName);
                radio.AddAttribute(HtmlAttribute.DataBfield, Bfield.Name);
                if (readOnly)
                {
                    radio.AddAttribute(HtmlAttribute.Disabled, HtmlAttributeValue.ON);
                }

                firstRadio ??= radio;
                radio.WrapLable(intIdData.GetToken(Kernel), true).AppendTo(Controls);
            }

            // 注册客户端数据岛联动（无选项时无需注册）
            if (firstRadio != null)
            {
                Script.RegisterAfterJs(new JavascriptBuilder().JQuery(firstRadio).Append(".IntCiteBfieldRadioList();"));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Edata data = DataContext.Get<Edata>(DataName);
            if (TryGetPostBackValue(out int value))
            {
                data[Bfield.EntityIntCite.LocalIdFieldName] = value;
            }
        }
    }
}

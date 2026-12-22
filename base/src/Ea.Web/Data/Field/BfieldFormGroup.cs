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

using Ea.Authorization;
using Ea.Authorization.Field;
using Ea.Data;
using Ea.Net;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Div)]
    [SpecialParent(typeof(FormPanel), true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Generic))]
    [GuidAttribute("f4ef6f03-e133-46bb-a5dc-b38d17651b6b")] //036feff433e1bb46a5dcb38d17651b6b
    public sealed class BfieldFormGroup: FormGroup, IBfieldControl, IDataControl
    {
        private Bfield bfield;

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(Data1 = typeof(Edata), DataType2 = typeof(DataItemResource))]
        public string DataName
        {
            get;
            set;
        }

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
        /// 
        /// </summary>
        private Bfield Bfield
        {
            get { return bfield ??= GetBentity(EntityName).Get(BfieldName); }
        }

        /// <summary>
        /// 确保计算可见性
        /// </summary>
        public override void EnsureVisible()
        {
            if (IsDesigningControl || string.IsNullOrEmpty(BfieldName))
            {
                return;
            }

            if (!DataContext.Contains<BentityRuntimeAccess>())
            {
                return;
            }

            BentityRuntimeAccess access = DataContext.Get<BentityRuntimeAccess>(string.Empty);

            Bfield bfield = null;
            if (!string.IsNullOrEmpty(EntityName))
            {
                bfield = GetBentity(EntityName).Get(BfieldName);
            }

            if (bfield == null || bfield.RightMode == BfieldRightMode.None)
            {
                Visible = access.EnsureGet(BfieldName).IsReadable();
                return;
            }

            // 字段授权直接决定表单分组是否显示：
            // 查询场景看查询位；新增/修改场景看“查询位或对应操作位”。
            BfieldPurviewTypes types = bfield.GetPurviewTypes(RunningContext);
            bool readable = (types & BfieldPurviewTypes.Read) > 0;
            switch (access.Usage)
            {
                case BfieldRightUsage.Add:
                    Visible = readable || (types & BfieldPurviewTypes.Add) > 0;
                    break;

                case BfieldRightUsage.Modify:
                    Visible = readable || (types & BfieldPurviewTypes.Modify) > 0;
                    break;

                default:
                    Visible = readable;
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            // FormPanel 只遍历直接子 FormGroup；这里再执行一次，确保字段分组自身也按字段授权计算
            EnsureVisible();
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string LabelCssName
        {
            get
            {
                if (Bfield.IsEmptiable)
                {
                    return base.LabelCssName;
                }

                // 可编辑时，才显示
                if (IsDesigningControl)
                {
                    return "required";
                }

                if (DataContext.Contains<BentityRuntimeAccess>())
                {
                    BentityRuntimeAccess bentityRuntimeAccess = DataContext.Get<BentityRuntimeAccess>();
                    if (!bentityRuntimeAccess.WritableIsNull)
                    {
                        return "required";
                    }
                }

                return base.LabelCssName;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void OnRenderingLabelSpanTag(HtmlWriter writer)
        {
            string editTip = Bfield.GetEditTip(RunningContext);
            if (!string.IsNullOrEmpty(editTip))
            {
                writer.AddAttribute("data-bs-toggle", "tooltip");
                writer.AddAttribute("data-bs-title", editTip);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderWhenLabelEmpty(HtmlWriter writer)
        {
            HttpUtil.HtmlEncode(Bfield.DisplayName.Get(RunningContext) ?? BfieldName, writer);
        }
    }
}

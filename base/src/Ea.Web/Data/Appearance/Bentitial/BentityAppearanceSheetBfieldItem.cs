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

using Ea.Data;
using Ea.UI;
using Ea.Web.Data.Field;
using Ea.Web.UI;
using Ea.Web.UI.Designable;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data.Appearance.Bentitial
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("d0276d03-41bf-4544-976f-1455871529ff")] //036d27d0bf414445976f1455871529ff
    public sealed class BentityAppearanceSheetBfieldItem: BentityAppearanceSheetItem
    {
        private Bfield bfield;

        /// <summary>
        /// 
        /// </summary>
        public BentityAppearanceSheetBfieldItem()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        internal BentityAppearanceSheetBfieldItem(Bfield bfield)
        {
            this.bfield = bfield;
            BfieldName = bfield.Name;
            Id = Comb.NewComb();
            if (bfield is ChildBfield)
            {
                LabelIsHidden = true;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public string BfieldName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public Bfield Bfield
        {
            get { return bfield; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return Bfield == null ? BfieldName : Bfield.GetDesigningDisplayName(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        protected override void InitializeViewControl(IRunningContext runningContext, Control control)
        {
            base.InitializeViewControl(runningContext, control);
            InitializeControl(runningContext, control);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        protected override void InitializeEditControl(IRunningContext runningContext, Control control)
        {
            base.InitializeEditControl(runningContext, control);
            InitializeControl(runningContext, control);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        private void InitializeControl(IRunningContext runningContext, Control control)
        {
            if (control is IBfieldControl bfieldControl)
            {
                bfieldControl.EntityName = Bfield.Parent.EntityName;
                bfieldControl.BfieldName = Bfield.Name;
            }

            if (control is AbstractHtmlA htmlA)
            {
                htmlA.UsualTarget = AnchorTarget.Modal;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            bfield = Parent.Parent.Bentity.Get(BfieldName);

            ControlCreationOptions creationOptions = new ControlCreationOptions(new HtmlDiv(), null);
            creationOptions.Bfield = Bfield;

            SetViewDefaultControlType(runningContext.Kernel, ControlAnatomy.GetAllBfieldControlType(runningContext, creationOptions, DataControlTargets.View).FirstOrDefault());
            SetEditDefaultControlType(runningContext.Kernel, ControlAnatomy.GetAllBfieldControlType(runningContext, creationOptions, DataControlTargets.Edit).FirstOrDefault());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override Grid12Colspan GetItemDefaultColspan(IRunningContext runningContext)
        {
            return Bfield.GetUsualWidth();
        }
    }
}

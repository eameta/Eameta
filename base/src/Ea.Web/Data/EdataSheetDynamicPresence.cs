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
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.Data.Field;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class EdataSheetDynamicPresence : AbstractDynamicPresence<FormPanel>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfieldItem"></param>
        /// <param name="designing"></param>
        /// <param name="control"></param>
        /// <returns></returns>
        protected abstract bool TryCreateControl(IRunningContext runningContext, BentityAppearanceSheetBfieldItem bfieldItem, bool designing, out Control control);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, FormPanel root)
        {
            Kernel kernel = runningContext.Kernel;
            DataItemResource dataItemResource = root.DataResource.Items.Get<Edata>(String.Empty);
            BentityAppearance bentityAppearance = runningContext.Service<IBentityAppearanceService>().Get(dataItemResource.GetSpec<Bentity>().EntityName);
            LoadWithAppearance(runningContext, designing, parent, root, GetSheet(runningContext, root, bentityAppearance), null);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        /// <param name="bentityAppearanceSheet"></param>
        /// <param name="listener"></param>
        public void LoadWithAppearance(IRunningContext runningContext, bool designing, Control parent, FormPanel root, BentityAppearanceSheet bentityAppearanceSheet, IEdataSheetDynamicPresenceListener listener)
        {
            root.AddCss(SpacingCssName.MB2, LayoutCssName.Row, LayoutCssName.G2);

            ControlCollection container = root.Controls;

            foreach (BentityAppearanceSheetItem sheetItem in bentityAppearanceSheet.Items)
            {
                BentityAppearanceSheetBfieldItem bfieldItem = sheetItem as BentityAppearanceSheetBfieldItem;
                if (bfieldItem == null)
                {
                    // 暂不处理非字段型项
                    continue;
                }

                Control contentControl;
                if (!TryCreateControl(runningContext, bfieldItem, designing, out contentControl))
                {
                    continue;
                }

                BfieldFormGroup formGroup = Control.Create<BfieldFormGroup>()
                    .SetColspanXl(sheetItem.GetColspan(runningContext))
                    .AppendTo<BfieldFormGroup>(container);
                formGroup.EntityName = bfieldItem.Bfield.Parent.EntityName;
                formGroup.BfieldName = bfieldItem.BfieldName;
                formGroup.LabelIsHidden = bfieldItem.LabelIsHidden;
                if (listener != null)
                {
                    // 用于设计情况下实现一些设计动作
                    listener.OnFormGroupCreated(runningContext, sheetItem, formGroup);
                }

                // 内容
                ControlCollection contentContainer = formGroup.Body;
                if (IsWrapFieldset(contentControl))
                {
                    HtmlFieldset fieldset = new HtmlFieldset();
                    fieldset.AddCss(FieldsetCssName.Normal);
                    contentContainer.Add(fieldset);
                    fieldset.AddTitle(new BfieldDisplayNameText(bfieldItem.Parent.Parent.EntityName, bfieldItem.BfieldName));
                    contentContainer = fieldset.Body;
                }

                ProcessContentControl(runningContext, contentControl);
                contentContainer.Add(contentControl);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <param name="bentityAppearance"></param>
        /// <returns></returns>
        protected virtual BentityAppearanceSheet GetSheet(IRunningContext runningContext, FormPanel root, BentityAppearance bentityAppearance)
        {
            return bentityAppearance.DefaultSheet;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="contentControl"></param>
        /// <returns></returns>
        protected virtual bool IsWrapFieldset(Control contentControl)
        {
            return FormGroup.IsWrapFieldset(contentControl);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="contentControl"></param>
        protected virtual void ProcessContentControl(IRunningContext runningContext, Control contentControl)
        {
        }
    }
}

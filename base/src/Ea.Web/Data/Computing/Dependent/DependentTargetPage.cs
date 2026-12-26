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
using Ea.Data.Computing;
using Ea.Data.Computing.Dependent;
using Ea.Extensive;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Data.Computing.Dependent
{
    /// <summary>
    /// 
    /// </summary>
    [ProductAttribute(typeof(DependentTarget))]
    [GuidAttribute("e89c8303-0426-4e25-aaf0-41b1838925c8")] //03839ce82604254eaaf041b1838925c8
    sealed class DependentTargetPage : AbstractBentityComputingTargetPage<DependentTarget>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateProperties(OneDimCellPanel cellPanel)
        {
            base.CreateProperties(cellPanel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="body"></param>
        protected override void CreateBodyControls(HtmlDiv body)
        {
            base.CreateBodyControls(body);

            ButtonsBar bottom = ButtonsBar.CreateBottom();
            body.Controls.Add(bottom);

            DependentEnsureTargetBatchProcessingButton ensureTargetButton = new DependentEnsureTargetBatchProcessingButton();
            ensureTargetButton.AddDataBinding(delegate (Control control, DependentTarget dt)
            {
                control.As<DependentEnsureTargetBatchProcessingButton>().EntityName = dt.TargetEntityName;
            });
            ensureTargetButton.Append(new HtmlText("确保生成依存目标"));
            bottom.Right.Append(ensureTargetButton);

            DependentCleanDuplicateBatchProcessingButton cleanDuplicateButton = new DependentCleanDuplicateBatchProcessingButton();
            cleanDuplicateButton.AddDataBinding(delegate (Control control, DependentTarget dt)
            {
                control.As<DependentCleanDuplicateBatchProcessingButton>().EntityName = dt.TargetEntityName;
            });
            cleanDuplicateButton.Append(new HtmlText("清理重复依存目标"));
            bottom.Right.Append(cleanDuplicateButton);
        }
    }
}

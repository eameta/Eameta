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
using Ea.Data.Computing.NumericOffset;
using Ea.Extensive;
using Ea.Web.Data;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Data.Computing.NumericOffset
{
    /// <summary>
    /// 
    /// </summary>
    [ProductAttribute(typeof(NumericOffsetTarget))]
    [GuidAttribute("ed9c8303-b5eb-418b-a97a-372b0a3ec94b")] //03839cedebb58b41a97a372b0a3ec94b
    sealed class NumericOffsetTargetPage: AbstractBentityComputingTargetPage<NumericOffsetTarget>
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

            NumericOffsetEnsureTargetBatchProcessingButton ensureTargetButton = new NumericOffsetEnsureTargetBatchProcessingButton();
            ensureTargetButton.AddDataBinding(delegate (Control control, NumericOffsetTarget not)
            {
                control.As<NumericOffsetEnsureTargetBatchProcessingButton>().EntityName = not.TargetEntityName;
                // 没有任何“自动添加”策略的联动模型时，不需要展示“确保生成偏移目标”按钮
                control.Visible = not.Computings.OfType<NumericOffsetComputing>().Any(computing => computing.MissingTargetTreatment == NumericOffsetMissingTargetTreatment.New);
            });
            ensureTargetButton.Append(new HtmlText("确保生成偏移目标"));
            bottom.Right.Append(ensureTargetButton);

            //
            EdataBatchProcessingButton<NumericOffsetRecomputeBatchProcessing> recomputeButton = new EdataBatchProcessingButton<NumericOffsetRecomputeBatchProcessing>();
            recomputeButton.AddDataBinding(delegate(Control control, NumericOffsetTarget not)
            {
                control.As<EdataBatchProcessingButton<NumericOffsetRecomputeBatchProcessing>>().EntityName = not.TargetEntityName;
            });
            recomputeButton.Append(new HtmlText("重算偏移"));
            bottom.Right.Append(recomputeButton);
        }
    }
}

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

            NumericOffsetEnsureTargetBgTaskButton ensureTargetButton = new NumericOffsetEnsureTargetBgTaskButton();
            ensureTargetButton.AddDataBinding(delegate (Control control, NumericOffsetTarget not)
            {
                control.As<NumericOffsetEnsureTargetBgTaskButton>().EntityName = not.TargetEntityName;
            });
            ensureTargetButton.Append(new HtmlText("确保生成偏移目标"));
            bottom.Right.Append(ensureTargetButton);

            //
            EdataBgTaskButton<NumericOffsetRecomputeBgTask> recomputeButton = new EdataBgTaskButton<NumericOffsetRecomputeBgTask>();
            recomputeButton.AddDataBinding(delegate(Control control, NumericOffsetTarget not)
            {
                control.As<EdataBgTaskButton<NumericOffsetRecomputeBgTask>>().EntityName = not.TargetEntityName;
            });
            recomputeButton.Append(new HtmlText("重算偏移"));
            bottom.Right.Append(recomputeButton);
        }
    }
}

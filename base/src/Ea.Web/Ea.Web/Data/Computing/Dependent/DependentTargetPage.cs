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

            DependentEnsureTargetBgTaskButton ensureTargetButton = new DependentEnsureTargetBgTaskButton();
            ensureTargetButton.AddDataBinding(delegate (Control control, DependentTarget dt)
            {
                control.As<DependentEnsureTargetBgTaskButton>().EntityName = dt.TargetEntityName;
            });
            ensureTargetButton.Append(new HtmlText("确保生成依存目标"));
            bottom.Right.Append(ensureTargetButton);
        }
    }
}

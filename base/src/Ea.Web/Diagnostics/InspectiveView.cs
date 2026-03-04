using System;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Diagnostics;
using Ea.Web.UI;

namespace Ea.Web.Diagnostics
{
    /// <summary>
    /// 诊断信息查看
    /// </summary>
    [QueryString(PARAM_TYPE, typeof (Type), true)]
    [GuidAttribute("03d77403-2392-41a3-8252-9928d2351fd6")] //0374d7039223a34182529928d2351fd6
    internal sealed class InspectiveView : AbstractPageControl
    {
        public const string PARAM_TYPE = "Type";

        private HtmlPre viewControl;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(DiagnosisManager.GetManager(Kernel).Get(QueryString.Get<Type>(PARAM_TYPE)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<IInspective>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureChildControls();

            IInspective diagnosis = DataContext.Get<IInspective>();
            PageSubtitle = diagnosis.GetType().FullName;
            viewControl.Content = diagnosis.Inspect(RunningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            CreateHead(Controls, MdiHeadCssName.Default, true);

            HtmlDiv body = CreateBody(Controls);
            body.Controls.Add(viewControl = new HtmlPre());
        }
    }
}
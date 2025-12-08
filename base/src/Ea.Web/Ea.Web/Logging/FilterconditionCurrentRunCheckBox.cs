using System.Collections.Generic;
using Ea.Data;
using Ea.Logging;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class FilterconditionCurrentRunCheckBox<T> : Control where T: AbstractLogFiltercondition
    {
        private readonly HtmlInputCheckBox checkBox;

        /// <summary>
        /// 
        /// </summary>
        public FilterconditionCurrentRunCheckBox()
            : base(DataResourceCreatingType.Inherit)
        {
            Controls.Add(checkBox = new HtmlInputCheckBox());
            HtmlLabel label = new HtmlLabel();
            Controls.Add(label);
            label.ForControl = checkBox;
            label.Content = "本次运行";
            label.AddCss(FormCssName.FormCheckLabel);
            checkBox.IsPostBackOnClick = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            T filtercondition = current.Get<T>();
            current.Set(filtercondition.CurrentRun);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            current.Add<bool>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            checkBox.InitialChecked = DataContext.Get<bool>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            base.CollectControl(prodromal);
            T filtercondition = DataContext.Get<T>();
            checkBox.InitialChecked = DataContext.Get<bool>();
            filtercondition.CurrentRun = checkBox.IsChecked();
        }
    }
}
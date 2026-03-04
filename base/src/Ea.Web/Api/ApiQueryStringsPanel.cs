using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Api
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ApiQueryStringsPanel : Control, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        public ApiQueryStringsPanel() : base(DataResourceCreatingType.InheritClearMulti)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.SetMulti(parent.Get<ResponderMold>().QueryStrings);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<QueryString>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            Visible = DataContext.CountMulti() > 0;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            HtmlFieldset fieldset = new HtmlFieldset();
            fieldset.AddCss(FieldsetCssName.Normal);
            Controls.Add(fieldset);
            // 标题
            fieldset.AddTitle(GetPropertyString<ResponderMold>(nameof(ResponderMold.QueryStrings)));

            Table grid = Table.CreateSecond();
            grid.ColumnEval<QueryString>(GetPropertyString<QueryString>(nameof(Responsive.QueryString.Name)), nameof(Responsive.QueryString.Name));
            grid.ColumnEval<QueryString>(GetString(UsualText.Type), nameof(Responsive.QueryString.DataType)).AddAllCss(TextCssName.TextCenter);
            grid.ColumnBoolean<QueryString>(GetPropertyString<QueryString>(nameof(Responsive.QueryString.IsRequired)), nameof(Responsive.QueryString.IsRequired)).AddAllCss(TextCssName.TextCenter);
            grid.ColumnWith<HtmlText>(GetString(UsualText.Comment), (htmlText) => 
            {
                htmlText.AddDataBinding((dataContext, control) =>
                {
                    QueryString queryString = dataContext.Get<QueryString>();
                    ResponderMold mold = dataContext.Get<ResponderMold>();
                    control.As<HtmlText>().Value = queryString.GetComment(control.Kernel, mold.Type);
                });
            });
            fieldset.Body.Add(grid);
        }
    }
}

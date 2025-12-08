using Ea.Data;
using Ea.Dxl;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class EmlsPanel: Control
    {
        private readonly HtmlUl ul;

        /// <summary>
        /// 
        /// </summary>
        public EmlsPanel(): base(DataResourceCreatingType.InheritClearMulti)
        {
            Controls.Add(ul = new HtmlUl(true));
            ul.AddCss(TypographyCssName.ListUnstyled, BorderCssName.Border, BorderCssName.Rounded, SpacingCssName.P1);
            ul.ItemGroupCreate += Ul_ItemGroupCreate;
            ul.AfterItemGroupCreated += Ul_AfterItemGroupCreated;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <param name="groupIndex"></param>
        private void Ul_ItemGroupCreate(ControlCollection container, int groupIndex)
        {
            new HtmlLi(groupIndex).Append(new EmlPanel()).AppendTo(container);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        private void Ul_AfterItemGroupCreated(ControlCollection container)
        {
            new HtmlLi().Append(new EmlAddButton()).AppendTo(container);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            Emls emls = parent.Get<Emls>();
            current.SetMulti<KeyValuePair<string, Eml>>(emls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<KeyValuePair<string, Eml>>();
        }
    }
}

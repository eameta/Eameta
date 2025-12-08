using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.FileStoring;
using Ea.Globalization;
using Ea.Web.Data.File;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("19f79303-be70-402d-b26e-fa9ec9c50968")] //0393f71970be2d40b26efa9ec9c50968
    sealed class MultiSiciteBfieldViewDynamicPresence : AbstractDynamicPresence<MultiSiciteBfieldView>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        protected override void Load(IRunningContext runningContext, bool designing, Control parent, MultiSiciteBfieldView root)
        {
            MultiSiciteBfield bfield = runningContext.Service<IBentityService>().Get(root.EntityName).Get(root.BfieldName).As<MultiSiciteBfield>();

            root.AddCss(MultiPickerControlCssName.View);
            Repeater ul = new Repeater();

            if (designing)
            {
                RepeaterItem li = new RepeaterItem().AppendTo<RepeaterItem>(ul.Controls);
                LoadList(runningContext, bfield, li.Controls);
            }
            else
            {
                ul.ItemGroupCreate += delegate (ControlCollection container, int groupIndex)
                {
                    RepeaterItem li = new RepeaterItem(groupIndex).AppendTo<RepeaterItem>(container);
                    LoadList(runningContext, bfield, li.Controls);
                };
            }

            ul.AppendTo(root.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="multiBiciteBfield"></param>
        /// <param name="bentityFileSpecification"></param>
        /// <param name="container"></param>
        private void LoadList(IRunningContext runningContext, MultiSiciteBfield multiSiciteBfield, ControlCollection container)
        {
            BfieldText fileNameView = new BfieldText();
            fileNameView.EntityName = multiSiciteBfield.SiciteBfield.Parent.EntityName;
            fileNameView.BfieldName = multiSiciteBfield.SiciteBfield.Name;
            container.Add(Control.Create<HtmlSpan>(fileNameView).AddCss("item"));
        }
    }
}

using Ea.Data;
using Ea.Web.Data.Appearance.Bentitial;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Mold.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("a6757703-79c7-425c-a24f-929a1e0d5c2e")] //037775a6c7795c42a24f929a1e0d5c2e
    public sealed class SinglePickerPopupTablePanel: Control, INamingContainer
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            Table table;
            Controls.Add(table = new Table());

            Bentity bentity = DataResource.MultiItems.Get<Edata>(String.Empty).GetSpec<Bentity>();
            BentityAppearance bentityAppearance = Service<IBentityAppearanceService>().Get(bentity.EntityName);
            bentityAppearance.DefaultTable.LoadSinglePicker(RunningContext, IsDesigningControl, table);
        }
    }
}

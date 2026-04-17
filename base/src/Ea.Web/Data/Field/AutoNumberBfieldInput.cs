using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.AutoNumerical;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(AutoNumberBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field)]
    [XmlSerializable]
    [GuidAttribute("e3d06f03-cf8c-4732-911f-dd635be389e4")] //036fd0e38ccf3247911fdd635be389e4
    public sealed class AutoNumberBfieldInput : AbstractBfieldInput<string, AutoNumberBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        public AutoNumberBfieldInput() : base(HtmlInputType.Text)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            PlaceHolder = Service<IAutoNumberService>().Get(EntityName, BfieldName).GetDesigningPrompt(RunningContext);
            DataToggleType = UI.DataToggle.Tooltip;
            AddAttribute(HtmlAttribute.Title, "保存时自动分配");
            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".TextBfieldInput();"));
        }
    }
}

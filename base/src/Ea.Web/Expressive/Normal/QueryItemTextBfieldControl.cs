using Ea.Data;
using Ea.Expressive;
using Ea.Extensive;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("d1b98203-a857-4821-8f5b-9daf6ef983ec")] //0382b9d157a821488f5b9daf6ef983ec
    [Product(typeof(AbstractTextBfield))]
    [ControlTag(ControlTag.Query)]
    public sealed class QueryItemTextBfieldControl: QueryItemBfieldControl
    {
        readonly HtmlSelect<LikeMatchMode> modeSelect;
        readonly HtmlInputString input;

        /// <summary>
        /// 
        /// </summary>
        public QueryItemTextBfieldControl()
        {
            HtmlDiv inputGroup = new HtmlDiv();
            Body.Add(inputGroup);
            inputGroup.AddCss(InputGroupCssName.InputGroup);
            inputGroup.Controls.Add(modeSelect = new HtmlSelect<LikeMatchMode>());
            modeSelect.EnhancePluginEnable = false;
            modeSelect.SortEnable = false;
            modeSelect.FocusDisable = true;
            inputGroup.Controls.Add(input = new HtmlInputString());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            modeSelect.AddOption(GetString(LikeMatchMode.Start), LikeMatchMode.Start);
            modeSelect.AddOption(GetString(LikeMatchMode.End), LikeMatchMode.End);
            modeSelect.AddOption(GetString(LikeMatchMode.Any), LikeMatchMode.Any);
            modeSelect.AddOption(GetString(LikeMatchMode.Advance), LikeMatchMode.Advance);
            modeSelect.AddStyle("max-width", "fit-content");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression GetCurrentCondition()
        {
            string text;
            if (input.TryGetPostBackValue(out text))
            {
                if (string.IsNullOrEmpty(text))
                {
                    return null;
                }

                return new LikeExpression(QueryItemBfield.Variables[0], modeSelect.GetPostBackValue(), text);
            }
            return null;
        }
    }
}

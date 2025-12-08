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
    [GuidAttribute("2d248303-1cc1-4eea-84cb-d093469c90ad")] //0383242dc11cea4e84cbd093469c90ad
    [Product(typeof(BooleanBfield))]
    [ControlTag(ControlTag.Query)]
    public sealed class QueryItemBooleanBfieldControl : QueryItemBfieldControl
    {
        readonly HtmlSelect<int> select;

        /// <summary>
        /// 
        /// </summary>
        public QueryItemBooleanBfieldControl()
        {
            Body.Add(select = new HtmlSelect<int>());
            select.NonselectOptionEnable = true;
            select.SetNonselectValue(0);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            BooleanBfield bfield = QueryItemBfield.Bfield.As<BooleanBfield>();
            select.NonselectOptionText = GetString(UsualText.NotTakenBrackets);
            select.AddOption(bfield.GetTrueText(RunningContext), 1);
            select.AddOption(bfield.GetFalseText(RunningContext), -1);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression GetCurrentCondition()
        {
            int value;
            if (!select.TryGetPostBackValue(out value) || value == 0)
            {
                return null;
            }

            return new EqExpression(QueryItemBfield.Variables[0], ValueExpression.Create(value > 0));
        }
    }
}

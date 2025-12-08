using Ea.Data;
using Ea.Web.Data.Field;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DataKeyView: AbstractHtmlElementControl, IDataControl
    {
        private readonly HtmlText tokenView;

        /// <summary>
        /// 
        /// </summary>
        public DataKeyView() : base(HtmlTag.Span)
        {
            Controls.Add(tokenView = new HtmlText());
        }

        /// <summary>
        /// 
        /// </summary>
        public string DataName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            DataKey dataKey = DataContext.Get<DataKey>(DataName);
            if (dataKey.IsEmpty)
            {
                tokenView.Value = GetString(UsualText.Empty);
                return;
            }

            string token;
            if (Inquiry.TryGetToken(RunningContext, dataKey, out token))
            {
                tokenView.Value = token;
            }
            else
            {
                tokenView.Value = dataKey.Id.ToString();
            }
        }
    }
}

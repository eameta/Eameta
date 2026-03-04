using System;
using Ea.Data;
using Ea.Web.Configuration;
using Ea.Web.UI;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class DataIslandInput : Control
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            string paramName = WebConfiguration.GetCurrent(Kernel).DataIslandParamName;

            Comb dataIslandId;
            if (!TryGetDataIslandId(paramName, out dataIslandId))
            {
                return;
            }

            JavascriptBuilder js = new JavascriptBuilder().Append("(function(){")
                .Append("Ea.Island=new Ea.Data.Island(").Comb(dataIslandId).Append(");")
                .Append("})();");
            Script.RegisterAfterJs(js);

            writer.RenderInputHidden(paramName, Plain.Serialize(dataIslandId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="paramName"></param>
        /// <param name="dataIslandId"></param>
        /// <returns></returns>
        private bool TryGetDataIslandId(string paramName, out Comb dataIslandId)
        {
            if (IsPostBack)
            {
                if (Form.TryGet(paramName, out dataIslandId))
                {
                    return true;
                }
            }
            else
            {
                if (QueryString.TryGet(paramName, out dataIslandId))
                {
                    return true;
                }
            }

            IDataIsland island = DataIsland;
            if (island != null)
            {
                dataIslandId = island.Id;
                return true;
            }

            dataIslandId = Comb.Empty;
            return false;
        }
    }
}
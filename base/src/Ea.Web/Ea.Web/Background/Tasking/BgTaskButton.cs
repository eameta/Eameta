using Ea.Background.Tasking;
using Ea.Data;
using Ea.Json;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Background.Tasking
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BgTaskButton<T>: AbstractHtmlButton where T: BgTask, new()
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected abstract UrlBuilder GetCreateTaskUrlBuilder();

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            IsShowClientId = true;
            Attributes.Add(HtmlAttribute.Type, HtmlAttributeValue.BUTTON);

            if (CssName.IsEmpty())
            {
                CssName.Add(BtnCssName.Btn, BtnCssName.BtnPrimary);
            }

            JsonDictionary clientOptions = new JsonDictionary()
                .Add("button", ClientId)
                .Add("createUrl", GetCreateTaskUrlBuilder().ToAbsoluteUrl(RunningContext, Request))
                .Add("moveNextUrl", UrlBuilder.Create<BgTaskMoveNext>(Kernel).ToAbsoluteUrl(RunningContext, Request));

            Script.RegisterAfterJs(new JavascriptBuilder().Append("Ea.UI.bgTaskButton")
                .LeftBracket().Append(clientOptions).RightBracketSemicolon());
        }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Ea.Json;
using Ea.Web.Mold;
using Ea.Web.Script;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    sealed class RootJsLang: AbstractJavascriptNameObjectProvider, IJavascriptAddinLangProvider
    {
        /// <summary>
        /// 
        /// </summary>
        public override string[] Names
        {
            get { return CUtil.EmptyStrings; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public JsonDictionary Create(IRunningContext runningContext, CultureInfo culture)
        {
            Kernel kernel = runningContext.Kernel;
            JsonDictionary root = new JsonDictionary();
            root.Add("ADD", kernel.Resource.GetString(UsualText.Add))
                .Add("CANCEL", kernel.Resource.GetString(UsualText.Cancel))
                .Add("CONFIRM_PLEASE", kernel.Resource.GetString(UsualText.ConfirmPlease))
                .Add("DELETE", kernel.Resource.GetString(UsualText.Delete))
                .Add("MESSAGE", kernel.Resource.GetString(UsualText.Message))
                .Add("N_ITEMS", kernel.Resource.GetString(UsualTextTemplate.Items))
                .Add("OK", kernel.Resource.GetString(UsualText.Ok))
                .Add("REORDER", kernel.Resource.GetString(UsualText.Reorder))
                .Add("SELECT_IT", kernel.Resource.GetString(UsualText.SelectIt));
            return root;
        }
    }
}

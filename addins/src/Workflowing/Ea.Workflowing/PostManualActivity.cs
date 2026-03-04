using Ea.Globalization;
using Ea.Workflowing.Runtime;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 后加签
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("10ac9c03-3c54-4ac9-b974-a00b6da53315")] //039cac10543cc94ab974a00b6da53315
    public sealed class PostManualActivity : AbstractPrePostManualActivity
    {
        /// <summary>
        /// 模版
        /// </summary>
        public static readonly Comb TemplateId = Comb.NewComb("039ce64cdffe4240bacfa5b46051a0a0");

        /// <summary>
        /// 
        /// </summary>
        public override ActivityType Type => ActivityType.PostManual;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override MultilingualText GetDisplayNameCandidate()
        {
            return new ObjectMultilingualText(ActivityType.PostManual);
        }
    }
}

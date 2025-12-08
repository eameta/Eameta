using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Css
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(ICssService), typeof(IMetaCssItemService), typeof(IEnumCssItemService), typeof(INecessaryCssService))]
    sealed class CssService : AbstractService, ICssService
    {
        private EnumCssNameManager enumCssNames;

        private GlobalCss globalCss;

        /// <summary>
        /// 
        /// </summary>
        public EnumCssNameManager EnumCssNames
        {
            get { return enumCssNames; }
        }

        /// <summary>
        /// 
        /// </summary>
        public GlobalCss GlobalCss
        {
            get { return globalCss; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            enumCssNames = new EnumCssNameManager(runningContext);
            globalCss = new GlobalCss(runningContext, CssResourceManager.GetInstance(runningContext), MetaUtil.GetSingleton<NecessaryCss>(runningContext), enumCssNames);
        }
    }
}

using Ea.Web.Mold.Entitic;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;

namespace Ea.Web.Appearance
{
    /// <summary>
    /// 应用外观
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("70369d03-f111-4b7f-9dab-fb4bdde703b6")] //039d367011f17f4b9dabfb4bdde703b6
    public sealed class ApplicationAppearance : AbstractSingletonMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH = WebUtil.META_PATH_SEGMENT_WEB + MetaUtil.PATH_SEPARATOR + nameof(ApplicationAppearance);

        /// <summary>
        /// 通用分页导航布局
        /// </summary>
        public SnippetPresenceKey PaginationNavPresenceKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public SnippetPresenceKey EnsurePaginationNavPresenceKey(IRunningContext runningContext)
        {
            if (PaginationNavPresenceKey != null)
            {
                return PaginationNavPresenceKey;
            }

            SnippetPresence paginationNav = PaginationNav.CreateSnippetPresence(runningContext, "通用分页导航");

            runningContext.Transact(MetaUtil.CommentNew(runningContext, paginationNav),
                MetaUtil.CreateSetCommand(paginationNav),
                MetaUtil.CreateSetCommand(this));

            PaginationNavPresenceKey = paginationNav.SnippetPresenceKey;
            return PaginationNavPresenceKey;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return META_PATH;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class UrlRewritingInfo
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="urlRewriting"></param>
        private UrlRewritingInfo(UrlRewriting urlRewriting)
        {
            LastModifyAt = urlRewriting.LastModifyAt;
            Hash = urlRewriting.Hash;
            ItemCount = urlRewriting.Items.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        public DateTime LastModifyAt
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Hash
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public int ItemCount
        {
            get;
        }

        /// <summary>
        /// 设置为运行状态，用于判断当前是否应该对路径进行重写
        /// </summary>
        /// <param name="urlRewriting"></param>
        internal static void SetRunning(UrlRewriting urlRewriting)
        {
            Running = new UrlRewritingInfo(urlRewriting);
        }

        /// <summary>
        /// 
        /// </summary>
        public static UrlRewritingInfo Running
        {
            get;
            private set;
        }
    }
}

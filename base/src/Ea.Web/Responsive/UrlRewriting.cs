// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Ea.Meta;
using Ea.Web.Properties;
using Ea.Xml;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// URL重写
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("a2d77403-9df5-4498-878e-6ce3f77d225d")] //0374d7a2f59d9844878e6ce3f77d225d
    public sealed class UrlRewriting: AbstractSingletonMetaModel
    {
        private static readonly ILogger Logger = Log.GetLogger( MethodBase.GetCurrentMethod().DeclaringType );

        private const string FILE_NAME = "UrlRewriting.txt";
        internal const string META_PATH = WebUtil.META_PATH_SEGMENT_WEB + MetaUtil.PATH_SEPARATOR + "UrlRwriting";

        private readonly UrlRewritingItemCollection items = new UrlRewritingItemCollection();

        /// <summary>
        /// 
        /// </summary>
        public UrlRewritingItemCollection Items
        {
            get { return items; }
        }

        /// <summary>
        /// Hash值，用于判断内容是否有变化
        /// </summary>
        public string Hash
        {
            get;
            set;
        }

        /// <summary>
        /// 最近一次修改时间
        /// </summary>
        public DateTime LastModifyAt
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return META_PATH;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnSetting(IRunningContext runningContext)
        {
            base.OnSetting(runningContext);
            Hash = Items.SortAndHash(runningContext.Kernel);
            LastModifyAt = DateTimeUtil.Now();
        }

        #region 静态方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal static string GetFilePath(Kernel kernel)
        {
            return Path.Combine(kernel.Properties.EraConfigDirectory, FILE_NAME);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static UrlRewriting GetFromFile(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<UrlRewriting>(delegate { return LoadFromFile(kernel) ?? new UrlRewriting(); });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="urlRewriting"></param>
        internal static void SaveToFile(Kernel kernel, UrlRewriting urlRewriting)
        {
            File.WriteAllText(GetFilePath(kernel), XmlUtil.Serialize(kernel, urlRewriting));
            kernel.ObjectPool.ReleaseSingleton<UrlRewriting>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal static UrlRewriting Create(IRunningContext runningContext)
        {
            UrlRewriting urlRewriting = new UrlRewriting();
            foreach(ResponderMold mold in ResponderMold.GetManager(runningContext.Kernel).GetAll())
            {
                foreach (Responder responder in mold.GetResponders(runningContext))
                {
                    ResponderExtension extension = responder.GetExtension(runningContext);
                    UrlRewritingItem item = extension.GetUrlRewritingItem();
                    if (item != null)
                    {
                        urlRewriting.Items.Add(item);
                    }
                }
            }
            return urlRewriting;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        private static UrlRewriting LoadFromFile(Kernel kernel)
        {
            string filePath = GetFilePath(kernel);
            try
            {
                return File.Exists(filePath) ? XmlUtil.Deserialize<UrlRewriting>(kernel, FileUtil.ReadAllTextWithSafeMode(filePath)) : null;
            }
            catch(Exception ex)
            {
                Logger.Error(Formatter.String("Deserialize UrlRewriting from file ({0}).", filePath), ex);
                return null;
            }
        }

        #endregion
    }
}
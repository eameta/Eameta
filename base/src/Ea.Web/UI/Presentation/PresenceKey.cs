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
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Properties;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 展现标识基类
    /// </summary>
    public abstract class PresenceKey
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string META_PATH_ROOT = "Web" + MetaUtil.PATH_SEPARATOR + "Presence";
        /// <summary>
        /// 
        /// </summary>
        internal const string META_PATH_ROOT_PREFIX = META_PATH_ROOT + MetaUtil.PATH_SEPARATOR;

        /// <summary>
        /// 从元数据加载布局
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal Presence InternalLoad(IRunningContext runningContext)
        {
            string metaPath = BuildMetaPath();
            Presence presence = runningContext.GetObject(metaPath) as Presence;
            if (presence != null)
            {
                // 返回正在初始化的布局，避免死循环
                return presence;
            }

            presence = Load(runningContext);
            if (presence == null)
            {
                return null;
            }

            // 初始化过程可能会导致获取布局，造成死循环（比如：控件的数据资源初始化导致布局加载）
            // 所以在这里将正在初始化的布局存入运行上下文，避免出现死循环
            runningContext.SetObject(metaPath, presence);
            ((IPrimaryMetaModel)presence).Initialize(runningContext);
            return presence;
        }

        /// <summary>
        /// 从元数据加载布局
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected abstract Presence Load(IRunningContext runningContext);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public Presence Get(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            Presence presence = ((PresenceCacheService)runningContext.Service<IPresenceCacheService>()).NullSafeGet(runningContext, this);
            if (presence == null)
            {
                throw new PresenceException(Formatter.String(Resources.Ex_Ea_Web_UI_Presentation_PresenceKey_NotFound, ToString()));
            }
            return presence;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="presence"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, out Presence presence)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return (presence = ((PresenceCacheService)runningContext.Service<IPresenceCacheService>()).NullSafeGet(runningContext, this)) != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public abstract string BuildMetaPath();
    }
}

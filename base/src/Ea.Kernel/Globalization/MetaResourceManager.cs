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
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Ea.Globalization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class MetaResourceManager
    {
        private readonly ConcurrentDictionary<int, MetaResourceCultureManager> cultures; 

        /// <summary>
        /// 
        /// </summary>
        private MetaResourceManager()
        {
            cultures = new ConcurrentDictionary<int, MetaResourceCultureManager>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="culture"></param>
        /// <returns></returns>
        public MetaResourceCultureManager GetCulture(CultureInfo culture)
        {
            ArgumentValidation.CheckNull(nameof(culture), culture);
            return cultures.GetOrAdd(culture.LCID, delegate { return new MetaResourceCultureManager(culture); });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="lcid"></param>
        /// <returns></returns>
        public MetaResourceCultureManager GetCulture(int lcid)
        {
            return cultures.GetOrAdd(lcid, delegate { return new MetaResourceCultureManager(Util.GetCultureInfo(lcid)); });
        }

        /// <summary>
        /// 清空全部文化的资源缓存。
        /// </summary>
        public void Clear()
        {
            foreach (MetaResourceCultureManager culture in cultures.Values)
            {
                culture.Clear();
            }
        }

        /// <summary>
        /// 清空指定文化的资源缓存。
        /// </summary>
        /// <param name="lcid"></param>
        public void Clear(int lcid)
        {
            MetaResourceCultureManager culture;
            if (cultures.TryGetValue(lcid, out culture))
            {
                culture.Clear();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static MetaResourceManager GetManager(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<MetaResourceManager>(delegate { return new MetaResourceManager(); });
        }
    }
}

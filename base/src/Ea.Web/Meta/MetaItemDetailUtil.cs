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

using Ea.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Meta
{
    /// <summary>
    /// 
    /// </summary>
    public static class MetaItemDetailUtil
    {
        const string KEY = "IMetaItemDetailProvider/Ea.Web.Meta.MetaItemDetailUtil/5xqpmjnufrcwme641p3n5j8opo";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static UrlBuilder GetUrl(IRunningContext runningContext, MetaModelSource source, MetaModelKey key)
        {
            IMetaItemDetailProvider provider = GetProvider(runningContext.Kernel).Value;
            if (provider == null)
            {
                return null;
            }
            return provider.Create(runningContext, source, key);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        private static ClassNullable<IMetaItemDetailProvider> GetProvider(Kernel kernel)
        {
            return (ClassNullable<IMetaItemDetailProvider>)kernel.ObjectPool.EnsureGet(KEY, delegate
                    {
                        IList<Type> types = kernel.Extension.SimpleClass(AddinTypes.Web, typeof(IMetaItemDetailProvider)).Types;
                        if (types.Count == 0)
                        {
                            return new ClassNullable<IMetaItemDetailProvider>(null);
                        }
                        return new ClassNullable<IMetaItemDetailProvider>(kernel.CreateInstance<IMetaItemDetailProvider>(types[0]));
                    });
        }
    }
}

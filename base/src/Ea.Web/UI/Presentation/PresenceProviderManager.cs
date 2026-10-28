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
using System.Text;
using Ea.Design;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PresenceProviderManager
    {
        private readonly Dictionary<Type, IPresenceProvider> dictionary = new Dictionary<Type, IPresenceProvider>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private PresenceProviderManager(Kernel kernel)
        {
            foreach(IPresenceProvider provider in kernel.Extension.SimpleClass(typeof(IPresenceProvider)).CreateInstances<IPresenceProvider>(kernel))
            {
                dictionary.Add(provider.GetType(), provider);
            }
        }

        /// <summary>
        /// 找出与目标控件匹配的布局提供器，同时返回最匹配和匹配两张结果
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        public (List<IPresenceProvider>, List<IPresenceProvider>) Match(IRunningContext runningContext, Control root)
        {
            List<IPresenceProvider> bests = new List<IPresenceProvider>();
            List<IPresenceProvider> normals = new List<IPresenceProvider>();
            root.SetDesiningRunningContext(runningContext);
            try
            {
                foreach (IPresenceProvider provider in dictionary.Values)
                {
                    MatchLevel level = provider.Match(runningContext, root);
                    switch (level)
                    {
                        case MatchLevel.BestMatch:
                            bests.Add(provider);
                            break;

                        case MatchLevel.Match:
                            normals.Add(provider);
                            break;
                    }
                }
            }
            finally
            {
                root.UnsetDesiningRunningContext(GetType().FullName);
            }
            return (bests, normals);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public IPresenceProvider Get(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return dictionary[type];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static PresenceProviderManager GetInstance(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<PresenceProviderManager>(delegate { return new PresenceProviderManager(kernel); });
        }
    }
}

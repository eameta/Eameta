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
using Ea.PlainSerialization;
using Ea.Web.Properties;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    sealed class PresenceKeyPlainSerializer : AbstractPlainSerializer<PresenceKey>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, PresenceKey value)
        {
            return value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="localPath"></param>
        /// <returns></returns>
        protected override PresenceKey Deserialize(Kernel kernel, string localPath)
        {
            if (localPath.StartsWith(PresenceKey.META_PATH_ROOT_PREFIX))
            {
                localPath = localPath.Substring(PresenceKey.META_PATH_ROOT_PREFIX.Length);
            }

            string[] pathSegments = MetaUtil.Split(localPath);
            if (pathSegments.Length <= 1)
            {
                throw new PresenceException(Formatter.String(Resources.Ex_Ea_Web_UI_Presentation_PresenceKeyPlainSerializer_BadFormat, localPath));
            }

            return GetKeyFactory(kernel).Create(kernel, pathSegments);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        private static KeyFactory GetKeyFactory(Kernel kernel)
        {
// ReSharper disable RedundantTypeArgumentsOfMethod
            return kernel.ObjectPool.GetSingleton<KeyFactory>(delegate { return new KeyFactory(kernel); });
// ReSharper restore RedundantTypeArgumentsOfMethod
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class KeyFactory
        {
            private readonly Dictionary<string, IPresenceKeyFactory> dictionary = new Dictionary<string, IPresenceKeyFactory>();

            public KeyFactory(Kernel kernel)
            {
                foreach(IPresenceKeyFactory factory in kernel.Extension.CreateInstances<IPresenceKeyFactory>(AddinTypes.Web))
                {
                    dictionary.Add(factory.Root, factory);
                }
            }

            public PresenceKey Create(Kernel kernel, string[] pathSegments)
            {
                string root = pathSegments[0];
                return dictionary[root].Create(kernel, pathSegments);
            }
        }
    }
}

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

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public static class ConfigurationAccessor
    {
        static IConfiguration _configuration;
        static IDisposable disposable;
        static readonly ConcurrentDictionary<string, object> sections = new ConcurrentDictionary<string, object>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="configuration"></param>
        public static void Initialize(IConfiguration configuration)
        {
            if (disposable != null)
            {
                disposable.Dispose();
            }

            _configuration = configuration;
            disposable = ChangeToken.OnChange(() => _configuration.GetReloadToken(), () => OnConfigurationChanged());
        }

        /// <summary>
        /// 
        /// </summary>
        private static void OnConfigurationChanged()
        {
            sections.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sectionName"></param>
        /// <returns></returns>
        public static T GetSection<T>(string sectionName) where T : new()
        {
            return (T)sections.GetOrAdd(sectionName, key =>
            {
                IConfigurationSection section = _configuration.GetSection(key);
                T t = section.Exists() ? section.Get<T>() : new T();
                if (t is IConfigurationInitialization configurationInitialization)
                {
                    configurationInitialization.EnsureInitialized(section);
                }
                return t;
            });
        }
    }
}

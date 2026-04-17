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

using Ea.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Text
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class CharFilterManager
    {
        private readonly Dictionary<Type, ICharFilter> filters = new Dictionary<Type, ICharFilter>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private CharFilterManager(Kernel kernel)
        {
            foreach(ICharFilter filter in kernel.Extension.SimpleClass(AddinTypes.All, typeof(ICharFilter)).CreateInstances<ICharFilter>(kernel))
            {
                filters.Add(filter.GetType(), filter);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<Type> GetAllTypes()
        {
            return filters.Keys;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public ICharFilter Get(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            try
            {
                return filters[type];
            }
            catch(KeyNotFoundException ex)
            {
                throw new EaException(string.Format("找不到类型为“{0}”的过滤器。", type), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static CharFilterManager GetInstance(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<CharFilterManager>(() => new CharFilterManager(kernel));
        }
    }
}

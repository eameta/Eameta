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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Individual
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class IndividualityTypeManager
    {
        readonly Dictionary<Comb, Type> idMap = new Dictionary<Comb, Type>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private IndividualityTypeManager(Kernel kernel)
        {
            foreach (Type type in kernel.Extension.ConcreteClass(typeof(Individuality)).Types)
            {
                idMap.Add(Util.GetTypeFixedId(type), type);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out Type type)
        {
            return idMap.TryGetValue(id, out type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static IndividualityTypeManager GetInstance(Kernel kernel)
        {
            return kernel.ObjectPool.GetSingleton<IndividualityTypeManager>(() => new IndividualityTypeManager(kernel));
        }
    }
}

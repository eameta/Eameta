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

namespace Ea.Logging
{
    /// <summary>
    /// 性能日志类型基类
    /// </summary>
    public abstract class Performance: IPerformance
    {
        readonly Comb id;

        /// <summary>
        /// 
        /// </summary>
        public Performance()
        {
            id = Util.GetTypeFixedId(GetType());
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get { return id; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public string GetDisplayName(Kernel kernel)
        {
            return kernel.Resource.GetString(GetType()) ?? GetType().Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static Comb GetId(Type type)
        {
            return Util.GetTypeFixedId(type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static Comb GetId<T>() where T: IPerformance
        {
            return Util.GetTypeFixedId(typeof(T));
        }

        /// <summary>
        /// 获取管理器
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static PerformanceManager GetManager(Kernel kernel)
        {
            return PerformanceManager.GetInstance(kernel);
        }
    }
}

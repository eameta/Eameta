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

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Extension
    {
        private readonly string expressionText;
        private readonly IList<Type> types;
        private readonly bool loadFromCache;
        private readonly DateTime creatingTime;
        private readonly TimeSpan timeConsuming;

        /// <summary>
        /// 扩展
        /// </summary>
        /// <param name="expressionText"></param>
        /// <param name="types"></param>
        /// <param name="loadFromCache"></param>
        /// <param name="timeConsuming"></param>
        internal Extension(string expressionText, IEnumerable<Type> types, bool loadFromCache, TimeSpan timeConsuming)
        {
#if DEBUG
            Debug.AssertIsNotEmpty(expressionText);
            Debug.AssertIsNotNull(types);
#endif

            this.expressionText = expressionText;
            this.types = new List<Type>(types).AsReadOnly();

            this.loadFromCache = loadFromCache;
            creatingTime = DateTime.Now;
            this.timeConsuming = timeConsuming;
        }

        /// <summary>
        /// 标识
        /// </summary>
        public string ExpressionText
        {
            get { return expressionText; }
        }

        /// <summary>
        /// 所有扩展类型
        /// </summary>
        public IList<Type> Types
        {
            get { return types; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Type GetFirst()
        {
            if (types.Count > 0)
            {
                return types[0];
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public List<T> CreateInstances<T>(Kernel kernel)
        {
            ArgumentValidation.CheckNull("kernel", kernel);

            List<T> results = new List<T>();
            foreach (Type type in types)
            {
                results.Add(kernel.CreateInstance<T>(type));
            }
            return results;
        }

        /// <summary>
        /// 扩展点数量
        /// </summary>
        public int Count
        {
            get { return types.Count; }
        }

        /// <summary>
        /// 是否从缓存中载入
        /// </summary>
        public bool LoadFromCache
        {
            get { return loadFromCache; }
        }

        /// <summary>
        /// 计算扩展耗时
        /// </summary>
        public TimeSpan TimeConsuming
        {
            get { return timeConsuming; }
        }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatingTime
        {
            get { return creatingTime; }
        }
    }
}
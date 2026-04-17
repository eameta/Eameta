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

using System.Collections;
using System.Collections.Generic;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ExpressionCollection : IEnumerable<Expression>
    {
        private readonly List<Expression> list;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressions"></param>
        internal ExpressionCollection(IEnumerable<Expression> expressions)
        {
            if (expressions != null)
            {
                list = new List<Expression>(expressions);
            }
            else
            {
                list = new List<Expression>();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public Expression this[int index]
        {
            get { return list[index]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public T First<T>() where T : Expression
        {
            if (list.Count == 0)
            {
                throw new EaException();
            }
            return (T) list[0];
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return list.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<Expression> IEnumerable<Expression>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator GetEnumerator()
        {
            return list.GetEnumerator();
        }
    }
}
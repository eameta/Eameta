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

namespace Ea.Data.Graphic
{
    /// <summary>
    /// 有向图可达性计算
    /// </summary>
    public class Reachability<T>
    {
        private readonly Dictionary<T, Dictionary<T, KeyValuePair<T, T>>> map = new Dictionary<T, Dictionary<T, KeyValuePair<T, T>>>();
        private readonly List<KeyValuePair<T, T>> vectors = new List<KeyValuePair<T, T>>();
        private KeyValuePair<T, T>? _suspiciousEdge;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        public void Add(T @from, T @to)
        {
            InnerAdd(from, to);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        private bool InnerAdd(T @from, T @to)
        {
            if (Equals(from, to))
            {
                return false;
            }

            Dictionary<T, KeyValuePair<T, T>> set;
            if (!map.TryGetValue(from, out set))
            {
                map.Add(from, set = new Dictionary<T, KeyValuePair<T, T>>());
            }
            if (!set.ContainsKey(to))
            {
                KeyValuePair<T, T> vector = new KeyValuePair<T, T>(from, to);
                set.Add(to, vector);
                vectors.Add(vector);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return vectors.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IList<KeyValuePair<T, T>> GetVectors()
        {
            return vectors.AsReadOnly();
        }

        /// <summary>
        /// 计算出所有可达性
        /// </summary>
        public void Calculate()
        {
            if (Count == 0)
            {
                return;
            }

            int counter = 0;
            do
            {
                counter++;
                if (counter > Count)
                {
                    string example = GetExampleEdge();
                    throw new EaException($"存在死循环: {example}");
                }

                if (CalculateOnce() == 0)
                {
                    break;
                }

            } while (true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private int CalculateOnce()
        {
            List<KeyValuePair<T, T>> addings = new List<KeyValuePair<T, T>>();
            foreach(KeyValuePair<T, Dictionary<T, KeyValuePair<T, T>>> keyValue in map)
            {
                T from = keyValue.Key;
                foreach(KeyValuePair<T, KeyValuePair<T, T>> toVector in keyValue.Value)
                {
                    Dictionary<T, KeyValuePair<T, T>> more;
                    if (map.TryGetValue(toVector.Key, out more))
                    {
                        foreach(T to2 in more.Keys)
                        {
                            if (!Contains(from, to2))
                            {
                                addings.Add(new KeyValuePair<T, T>(from, to2));
                            }
                        }
                    }
                }
            }

            // 尝试添加候选，并记录第一个被拒绝的边（通常是自环）
            foreach (KeyValuePair<T, T> adding in addings)
            {
                if (!InnerAdd(adding.Key, adding.Value))
                {
                    // 若尚未记录可疑边，则记录当前被拒绝的候选
                    if (!_suspiciousEdge.HasValue)
                        _suspiciousEdge = adding;
                }
            }
            return addings.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        private bool Contains(T from, T to)
        {
            Dictionary<T, KeyValuePair<T, T>> set;
            if (map.TryGetValue(from, out set))
            {
                return set.ContainsKey(to);
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Inspect()
        {
            StringBuilder builder = new StringBuilder();

            if (vectors.Count > 0)
            {
                foreach(KeyValuePair<T, T> vector in vectors)
                {
                    builder.Append("[")
                        .Append(vector.Key)
                        .Append(",")
                        .Append(vector.Value)
                        .Append("],");
                }
                builder.Length = builder.Length - 1;
            }

            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetExampleEdge()
        {
            // 优先返回疑似导致死循环的边（即被拒绝的候选）
            if (_suspiciousEdge.HasValue)
            {
                var edge = _suspiciousEdge.Value;
                return $"[{edge.Key},{edge.Value}]";
            }

            // 回退：取用户手动添加的第一条边
            if (vectors.Count > 0)
            {
                var first = vectors[0];
                return $"[{first.Key},{first.Value}]";
            }

            // 再回退：取 map 中第一个节点及其第一条边
            if (map.Count > 0)
            {
                var firstEntry = map.First();
                if (firstEntry.Value.Count > 0)
                {
                    var firstTo = firstEntry.Value.First();
                    return $"[{firstEntry.Key},{firstTo.Key}]";
                }
                return $"[{firstEntry.Key},?]";
            }
            return "no edge";
        }
    }
}

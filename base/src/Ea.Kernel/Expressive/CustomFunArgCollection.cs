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
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(CustomFunArg), false)]
    public sealed class CustomFunArgCollection: IEnumerable<CustomFunArg>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable
    {
        private readonly CustomFun owner;
        private readonly Dictionary<string, CustomFunArg> dictionary = new();
        private readonly List<CustomFunArg> list = new();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal CustomFunArgCollection(CustomFun owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="arg"></param>
        void IXmlEnumerable.Add(object arg)
        {
            Add((CustomFunArg)arg);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="arg"></param>
        public void Add(CustomFunArg arg)
        {
            ArgumentValidation.CheckNull(nameof(arg), arg);
            ArgumentValidation.CheckEmpty(nameof(arg.Name), arg.Name);

            arg.Parent = owner;
            dictionary.Add(arg.Name, arg);
            list.Add(arg);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public bool Remove(string name)
        {
            CustomFunArg arg;
            if (dictionary.TryGetValue(name, out arg))
            {
                list.Remove(arg);
                return dictionary.Remove(name);
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return dictionary.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public CustomFunArg Get(string name)
        {
            return dictionary[name];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public CustomFunArg NullSafeGet(string name)
        {
            CustomFunArg arg;
            return dictionary.TryGetValue(name, out arg) ? arg : null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="arg"></param>
        /// <returns></returns>
        public bool TryGet(string name, out CustomFunArg arg)
        {
            return dictionary.TryGetValue(name, out arg);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public CustomFunArg this[int index]
        {
            get { return list[index]; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool Contains(string name)
        {
            ArgumentValidation.CheckEmpty(nameof(name), name);
            return dictionary.ContainsKey(name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal object[] GetSamples(IRunningContext runningContext)
        {
            if (Count == 0)
            {
                return new object[0];
            }

            List<object> samples = new List<object>();
            foreach(CustomFunArg arg in this)
            {
                samples.Add(arg.GetSample(runningContext));
            }
            return samples.ToArray();
        }

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            foreach (CustomFunArg arg in this)
            {
                arg.InternalInitialize(runningContext);
            }
        }

        #endregion

        #region IEnumerator 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<CustomFunArg> IEnumerable<CustomFunArg>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

        #region ISecondaryMetaModelEnumerable

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
        {
            return Get(index);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        void ISecondaryMetaModelEnumerable.Remove(string index)
        {
            Remove(index);
        }

        #endregion

        #region IReorderable 成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="count"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        bool IReorderable.Move(int start, int count, int target)
        {
            if (!CUtil.Move(list, start, count, target))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="originalPositions"></param>
        void IReorderable.Reorder(int[] originalPositions)
        {
            CUtil.Reorder(list, originalPositions);
        }

        #endregion
    }
}

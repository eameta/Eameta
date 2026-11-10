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
using Ea.Data.Expressive;
using Ea.Json;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(WorkflowSpecUser), false)]
    public sealed class WorkflowSpecUserCollection : IEnumerable<WorkflowSpecUser>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable
    {
        private readonly Dictionary<string, WorkflowSpecUser> dictionary = new Dictionary<string, WorkflowSpecUser>();
        private readonly List<WorkflowSpecUser> list = new List<WorkflowSpecUser>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal WorkflowSpecUserCollection(WorkflowSpec owner)
        {
            Owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public WorkflowSpec Owner
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get => dictionary.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(object item)
        {
            Add((WorkflowSpecUser)item);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="user"></param>
        public void Add(WorkflowSpecUser user)
        {
            user.SetParentMetaModel(Owner);
            dictionary.Add(user.EntityName, user);
            list.Add(user);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public bool Contains(string entityName)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            return dictionary.ContainsKey(entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public WorkflowSpecUser Get(string entityName)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            return dictionary[entityName];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public bool Remove(string entityName)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            if (dictionary.TryGetValue(entityName, out WorkflowSpecUser user))
            {
                dictionary.Remove(entityName);
                list.Remove(user);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public JsonArray GetJson(IRunningContext runningContext)
        {
            JsonArray jsonArray = new JsonArray();
            foreach(var user in this)
            {
                jsonArray.Add(user.GetJson(runningContext));
            }
            return jsonArray;
        }

        #region IEnumerator 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<WorkflowSpecUser> IEnumerable<WorkflowSpecUser>.GetEnumerator()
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

        #region IReorderable

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="count"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public bool Move(int start, int count, int target)
        {
            return CUtil.Move(list, start, count, target);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="originalPositions"></param>
        public void Reorder(int[] originalPositions)
        {
            CUtil.Reorder(list, originalPositions);
        }

        #endregion
    }
}

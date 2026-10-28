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

using Ea.Meta;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 关联字段位集合（包括多个关联实体），可用于分析关系或者判断侦听项变化
    /// </summary>
    public sealed class JoinFieldBits: IEnumerable<JoinEntityFieldBits>
    {
        private readonly Entity entity;
        private readonly Dictionary<string, JoinEntityFieldBits> dictionary = new Dictionary<string,JoinEntityFieldBits>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        public JoinFieldBits(Entity entity)
        {
            this.entity = entity;
        }

        /// <summary>
        /// 
        /// </summary>
        public Entity Entity
        {
            get { return entity; }
        }

        /// <summary>
        /// 是否存在非根实体
        /// </summary>
        public bool HasNoRoot
        {
            get
            {
                if (dictionary.Count == 0)
                {
                    return false;
                }
                foreach(string key in dictionary.Keys)
                {
                    if (!String.IsNullOrEmpty(key))
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="joinFieldName"></param>
        public void Add(IRunningContext runningContext, string joinFieldName)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(joinFieldName), joinFieldName);
            Add(JoinField.Create(runningContext, entity.Name, joinFieldName));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinField"></param>
        public void Add(JoinField joinField)
        {
            ArgumentValidation.CheckNull(nameof(joinField), joinField);
            EnsureJoinEntity(joinField.JoinSequence).Add(joinField);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinFields"></param>
        public void AddRange(IEnumerable<JoinField> joinFields)
        {
            ArgumentValidation.CheckNull(nameof(joinFields), joinFields);
            foreach(JoinField joinField in joinFields)
            {
                Add(joinField);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinSequence"></param>
        /// <param name="fields"></param>
        public void AddRange(JoinSequence joinSequence, IEnumerable<EntityField> fields)
        {
            JoinEntityFieldBits joinEntityFieldBits = EnsureJoinEntity(joinSequence ?? new JoinSequence(entity));
            joinEntityFieldBits.AddRange(fields);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JoinEntityFieldBits EnsureRoot()
        {
            JoinEntityFieldBits result;
            if (!dictionary.TryGetValue(String.Empty, out result))
            {
                dictionary.Add(String.Empty, result = new JoinEntityFieldBits(new JoinSequence(Entity)));
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="configurator"></param>
        /// <param name="joinPrefix"></param>
        /// <returns></returns>
        public JoinEntityFieldBits EnsureJoinEntity(EntityConfigurator configurator, string joinPrefix)
        {
            joinPrefix = joinPrefix ?? String.Empty;
            JoinEntityFieldBits result;
            if (!dictionary.TryGetValue(joinPrefix, out result))
            {
                dictionary.Add(joinPrefix, result = new JoinEntityFieldBits(JoinSequence.Parse(configurator, Entity.Name, joinPrefix)));
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinSequence"></param>
        /// <returns></returns>
        public JoinEntityFieldBits EnsureJoinEntity(JoinSequence joinSequence)
        {
            JoinEntityFieldBits result;
            if (!dictionary.TryGetValue(joinSequence.ToString(), out result))
            {
                dictionary.Add(joinSequence.ToString(), result = new JoinEntityFieldBits(joinSequence));
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinPrefix"></param>
        /// <returns></returns>
        public JoinEntityFieldBits GetJoinEntity(string joinPrefix)
        {
            ArgumentValidation.CheckNull(nameof(joinPrefix), joinPrefix);
            return dictionary[joinPrefix];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public JoinFieldBits Merge(JoinFieldBits source)
        {
            ArgumentValidation.CheckNull(nameof(source), source);
            if (source.Entity != Entity)
            {
                throw new ArgumentException();
            }
            InternalMerge(source);
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="source"></param>
        internal void InternalMerge(JoinFieldBits source)
        {
            foreach(JoinEntityFieldBits sourceJoinEntityFieldBits in source)
            {
                string joinPrefix = sourceJoinEntityFieldBits.JoinSequence.ToString();
                JoinEntityFieldBits current;
                if (!dictionary.TryGetValue(joinPrefix, out current))
                {
                    dictionary.Add(joinPrefix, current = new JoinEntityFieldBits(sourceJoinEntityFieldBits.JoinSequence));
                }
                current.Bits.Or(sourceJoinEntityFieldBits.Bits);
            }
        }

        #region 处理批量查询

        /// <summary>
        /// 处理批量查询
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="criteria"></param>
        public void ProcessQuery(IRunningContext runningContext, ICriteria criteria)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(criteria), criteria);
            foreach(JoinEntityFieldBits fieldBits in this)
            {
                fieldBits.ProcessQuery(runningContext, criteria);
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<JoinEntityFieldBits> IEnumerable<JoinEntityFieldBits>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}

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
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public class JoinEntityFieldBits
    {
        private readonly JoinSequence joinSequence;
        private readonly EntityFieldBits bits;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinSequence"></param>
        public JoinEntityFieldBits(JoinSequence joinSequence)
        {
            this.joinSequence = joinSequence;
            bits = new EntityFieldBits(joinSequence.EndEntity);
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinSequence JoinSequence
        {
            get { return joinSequence; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Entity Entity
        {
            get { return JoinSequence.EndEntity; }
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityFieldBits Bits
        {
            get { return bits; }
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
        /// <param name="fields"></param>
        public void AddRange(IEnumerable<EntityField> fields)
        {
            ArgumentValidation.CheckNull(nameof(fields), fields);
            foreach (EntityField field in fields)
            {
                bits.Set(field, true);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinField"></param>
        public void Add(JoinField joinField)
        {
            ArgumentValidation.CheckNull(nameof(joinField), joinField);
            if (joinField.JoinSequence != JoinSequence)
            {
                throw new ArgumentException(String.Format("JoinSequence must be equal.({0} != {1})", joinField.JoinSequence.Inspect(), JoinSequence.Inspect()), "joinField");
            }
            bits.Set(joinField.Field, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="field"></param>
        public void Add(EntityField field)
        {
            ArgumentValidation.CheckNull(nameof(field), field);
            bits.Set(field, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        public void Add(string fieldName)
        {
            bits.Set(JoinSequence.EndEntity.Fields[fieldName], true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="criteria"></param>
        internal void ProcessQuery(IRunningContext runningContext, ICriteria criteria)
        {
            string joinPrefix = JoinSequence.ToString();
            foreach(EntityField entityField in Bits.GetFields())
            {
                if (entityField.IsLob && !criteria.IsIncludeLob)
                {
                    // 排除长数据
                    continue;
                }
                criteria.AddSelect(entityField.ToExpression(null, joinPrefix));
            }
        }
    }
}

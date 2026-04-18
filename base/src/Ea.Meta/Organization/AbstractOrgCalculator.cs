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
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Expressive;

namespace Ea.Organization
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractOrgCalculator
    {
        #region 写入直接关系

        /// <summary>
        /// 写入直接关系
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="target"></param>
        /// <param name="targetFrom"></param>
        /// <param name="targetTo"></param>
        /// <param name="source"></param>
        /// <param name="sourceFromJoinSequence"></param>
        /// <param name="sourceToJoinSequence"></param>
        /// <param name="isDirect"></param>
        /// <param name="handler"></param>
        protected static void InsertDirectJoin(IDao dao, Entity target, EntityIdCite targetFrom, EntityIdCite targetTo, Entity source, JoinSequence sourceFromJoinSequence, EntityItem sourceFrom, JoinSequence sourceToJoinSequence, EntityIdCite sourceTo, EntityField isDirect, Action<ICriteria> handler)
        {
            ICriteria criteria = dao.CreateCriteria(source.Name);
            AddCiteSelects(criteria, source, sourceFrom, sourceFromJoinSequence);
            AddCiteSelects(criteria, source, sourceTo, sourceToJoinSequence);
            if (isDirect != null )
            {
                criteria.AddSelect(ValueExpression.Create(true));
            }

            if (sourceFromJoinSequence != null && !sourceFromJoinSequence.IsEmpty)
            {
                criteria.Add(sourceFromJoinSequence.First.IdCiting.BuildNe(null, null, DataKey.Empty));
            }
            if (sourceToJoinSequence != null && !sourceToJoinSequence.IsEmpty)
            {
                criteria.Add(sourceToJoinSequence.First.IdCiting.BuildNe(null, null, DataKey.Empty));
            }

            List<string> sourceFields = new List<string>(isDirect == null ? 4 : 5);
            AddSourceFields(sourceFields, targetFrom);
            AddSourceFields(sourceFields, targetTo);
            if (isDirect != null)
            {
                sourceFields.Add(isDirect.Name);
            }

            if (handler != null)
            {
                handler(criteria);
            }

            dao.Insert(target.Name, sourceFields.ToArray(), criteria);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="fromTo"></param>
        /// <param name="idItem"></param>
        /// <param name="joinSequence"></param>
        private static void AddCiteSelects(ICriteria criteria, Entity fromTo, EntityItem idItem, JoinSequence joinSequence)
        {
            string joinPrefix = joinSequence?.ToString();
            if (idItem is not EntityIdCite idCite)
            {
                criteria.AddSelect(new VariableName(null, joinPrefix, fromTo.IdFieldName).CreateVariable())
                    .AddSelect(new Int32Expression(fromTo.Sn));
            }
            else
            {
                EntityBicite bicite = idCite as EntityBicite;
                if (bicite != null)
                {

                    criteria.AddSelect(new VariableName(null, joinPrefix, bicite.LocalIdFieldName).CreateVariable())
                        .AddSelect(new VariableName(null, joinPrefix, bicite.LocalTargetFieldName).CreateVariable())
                        .Add(bicite.BuildNe(null, joinPrefix, DataKey.Empty));
                }
                else
                {
                    EntitySicite sicite = (EntitySicite)idCite;
                    criteria.AddSelect(new VariableName(null, joinPrefix, sicite.LocalIdFieldName).CreateVariable())
                        .AddSelect(new Int32Expression(sicite.TargetEntity.Sn))
                        .Add(sicite.BuildNe(null, joinPrefix, DataKey.Empty));
                }
            }
        }

        #endregion

        #region 扩展计算间接关系

        /// <summary>
        /// 扩展计算间接关系
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="target"></param>
        /// <param name="targetFrom"></param>
        /// <param name="targetTo"></param>
        protected static void SpreadIndirectJoin(IDao dao, Entity target, EntityBicite targetFrom, EntityBicite targetTo)
        {
            string spreadJoinPrefix = String.Format("+{0}#-{1}#({2})", targetTo.Name, targetFrom.Name, target.Name);

            ICriteria criteria = dao.CreateCriteria(target.Name)
                .AddSelect(new VariableExpression(targetFrom.LocalIdFieldName))
                .AddSelect(new VariableExpression(targetFrom.LocalTargetFieldName))
                .AddSelect(new VariableName(null, spreadJoinPrefix, targetTo.LocalIdFieldName).CreateVariable())
                .AddSelect(new VariableName(null, spreadJoinPrefix, targetTo.LocalTargetFieldName).CreateVariable())
                .Distinct();

            // 排除已有关系
            string exclusiveSourcePrefix = criteria.GenerateSourcePrefix();

            ICriteria joinCriteria;
            criteria.Join(JoinType.LeftOuterJoin,
                              target.Name,
                              exclusiveSourcePrefix,
                              CreateExclusiveJoinCondition(exclusiveSourcePrefix, spreadJoinPrefix, targetFrom, targetTo),
                              out joinCriteria);

            criteria.Add(new IsNullExpression(new VariableName(exclusiveSourcePrefix, null, targetFrom.LocalTargetFieldName).CreateVariable()));

            List<string> sourceFieldNameList = new List<string>();
            AddSourceFields(sourceFieldNameList, targetFrom);
            AddSourceFields(sourceFieldNameList, targetTo);
            string[] sourceFileNames = sourceFieldNameList.ToArray();

            for (int i = 0; i < 30; i++)
            {
                int count = dao.Insert(target.Name, sourceFileNames, criteria);
                if (count == 0)
                {
                    break;
                }
            }
        }

        /// <summary>
        /// 创建排除子句的连接条件
        /// </summary>
        /// <param name="exclusiveSourcePrefix"></param>
        /// <param name="spreadJoinPrefix"></param>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        private static Expression CreateExclusiveJoinCondition(string exclusiveSourcePrefix, string spreadJoinPrefix, EntityBicite from, EntityBicite to)
        {
            Expression c1 = new EqExpression(
                new VariableName(exclusiveSourcePrefix, null, from.LocalTargetFieldName).CreateVariable(),
                new VariableName(null, null, from.LocalTargetFieldName).CreateVariable());
            Expression c2 = new EqExpression(
                new VariableName(exclusiveSourcePrefix, null, from.LocalIdFieldName).CreateVariable(),
                new VariableName(null, null, from.LocalIdFieldName).CreateVariable());

            Expression c3 = new EqExpression(
                new VariableName(exclusiveSourcePrefix, null, to.LocalTargetFieldName).CreateVariable(),
                new VariableName(null, spreadJoinPrefix, to.LocalTargetFieldName).CreateVariable());

            Expression c4 = new EqExpression(
                new VariableName(exclusiveSourcePrefix, null, to.LocalIdFieldName).CreateVariable(),
                new VariableName(null, spreadJoinPrefix, to.LocalIdFieldName).CreateVariable());

            return Expression.And(c1, c2, c3, c4);
        }

        #endregion

        #region 写入自身关系

        /// <summary>
        /// 写入自身关系
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="targetFrom"></param>
        /// <param name="targetTo"></param>
        /// <param name="isDirect"></param>
        /// <param name="sourceEntity"></param>
        /// <param name="handler"></param>
        protected static void InsertSelfJoin(IDao dao, EntityIdCite targetFrom, EntityIdCite targetTo, EntityField isDirect, Entity sourceEntity, Action<ICriteria> handler)
        {
            ICriteria criteria = dao.CreateCriteria(sourceEntity.Name);
            AddSelect(criteria, targetFrom, sourceEntity);
            AddSelect(criteria, targetTo, sourceEntity);
            if (isDirect != null)
            {
                criteria.AddSelect(ValueExpression.Create(true));
            }

            List<string> sourceFields = new List<string>(isDirect == null ? 4 : 5);
            AddSourceFields(sourceFields, targetFrom);
            AddSourceFields(sourceFields, targetTo);
            if (isDirect != null)
            {
                sourceFields.Add(isDirect.Name);
            }

            if (handler != null)
            {
                handler(criteria);
            }

            dao.Insert(targetFrom.Parent.Name, sourceFields.ToArray(), criteria);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="targetIdCite"></param>
        /// <param name="sourceEntity"></param>
        private static void AddSelect(ICriteria criteria, EntityIdCite targetIdCite, Entity sourceEntity)
        {
            criteria.AddSelect(new VariableName(null, null, sourceEntity.IdFieldName).CreateVariable());
            EntityBicite bicite = targetIdCite as EntityBicite;
            if (bicite != null)
            {
                criteria.AddSelect(new Int32Expression(sourceEntity.Sn));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourceFields"></param>
        /// <param name="targetIdCite"></param>
        private static void AddSourceFields(ICollection<string> sourceFields, EntityIdCite targetIdCite)
        {
            sourceFields.Add(targetIdCite.LocalIdFieldName);
            EntityBicite bicite = targetIdCite as EntityBicite;
            if (bicite != null)
            {
                sourceFields.Add(bicite.LocalTargetFieldName);
            }
        }

        #endregion
    }
}

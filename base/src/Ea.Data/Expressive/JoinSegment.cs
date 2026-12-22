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
using System.Globalization;
using System.Text;
using Ea.Data.Properties;
using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 关联片段，状如：+Area、-Partner(Contact) 等
    /// </summary>
    /// <remarks>
    /// 正向关系时：
    /// 1. 目标表作为ICriteria；
    /// 负向关系时：
    /// 1. 拥有者表作为ICriteria；
    /// </remarks>
    public sealed class JoinSegment
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string POSITIVE_SYMBOL = "+";
        /// <summary>
        /// 
        /// </summary>
        internal const char POSITIVE_SYMBOL_CHAR = '+';
        /// <summary>
        /// 
        /// </summary>
        internal const char NEGATIVE_SYMBOL_CHAR = '-';
        /// <summary>
        /// 
        /// </summary>
        internal const char INNER_JOIN_CHAR = 'i';
        /// <summary>
        /// 
        /// </summary>
        internal const char LEFT_JOIN_CHAR = 'l';
        /// <summary>
        /// 
        /// </summary>
        internal const char RIGHT_JOIN_CHAR = 'r';
        /// <summary>
        /// 
        /// </summary>
        internal const char FULL_JOIN_CHAR = 'f';

        // 基本属性（需要被克隆的）
        private JoinType joinType;
        private bool isNegative;
        private string citeName;
        private string biciteTargetEntityName;
        private string ownerEntityName;

        private JoinSequence sequence;
        private JoinSegment previous;
        private string joinPrefix;

        private EntitySicite sicite;
        private EntityBicite bicite;
        private int biciteTargetEntitySn;
        private EntityIntCite intCite;

        /// <summary>
        /// 关系所在的实体
        /// </summary>
        private Entity ownerEntity;

        /// <summary>
        /// 关系要关联到的实体
        /// </summary>
        private Entity targetEntity;

        /// <summary>
        /// 关系开始的实体
        /// </summary>
        private Entity startEntity;

        #region 构造函数

        /// <summary>
        /// 仅用于内部克隆使用
        /// </summary>
        private JoinSegment()
        {
        }

        /// <summary>
        /// 关系片段
        /// </summary>
        /// <param name="text"></param>
        public JoinSegment(string text)
        {
            ArgumentValidation.CheckEmpty(nameof(text), text);
            int textLength = text.Length;

            if (textLength < 2)
            {
                throw CreateSyntaxException(text);
            }

            // 以下是关系片段的范例：
            // -r!cite(table)
            // -l!cite#table1(table2)
            // -cite(table)
            // +r!cite#table1
            // +l!cite#table1
            // +r!cite
            // +cite

            // 方向判断
            switch (text[0])
            {
                case NEGATIVE_SYMBOL_CHAR:
                    isNegative = true;
                    break;

                case POSITIVE_SYMBOL_CHAR:
                    isNegative = false;
                    break;

                default:
                    throw CreateSyntaxException(text);
            }

            // 连接类型判断
            int start = 1;
            if (textLength > 2)
            {
                if (text[2] == '!')
                {
                    switch (text[1])
                    {
                        case INNER_JOIN_CHAR:
                            joinType = JoinType.InnerJoin;
                            break;

                        case LEFT_JOIN_CHAR:
                            joinType = JoinType.LeftOuterJoin;
                            break;

                        case RIGHT_JOIN_CHAR:
                            joinType = JoinType.RightOuterJoin;
                            break;

                        case FULL_JOIN_CHAR:
                            joinType = JoinType.FullJoin;
                            break;

                        default:
                            throw CreateSyntaxException(text);
                    }
                    start = 3;
                }
                else
                {
                    joinType = JoinType.InnerJoin;
                }
            }
            else
            {
                citeName = text[1].ToString(CultureInfo.InvariantCulture);
                return;
            }

            char[] buffer = new char[text.Length - start];
            int bufferLength = 0;
            for (int i = start; i < text.Length; i++)
            {
                char chr = text[i];
                switch (chr)
                {
                    case '#':
                        citeName = new string(buffer, 0, bufferLength);
                        biciteTargetEntityName = string.Empty;
                        bufferLength = 0;
                        break;

                    case '(':
                        if (!isNegative)
                        {
                            throw CreateSyntaxException(text);
                        }
                        if (citeName == null)
                        {
                            citeName = new string(buffer, 0, bufferLength);
                        }
                        else
                        {
                            biciteTargetEntityName = new string(buffer, 0, bufferLength);
                        }
                        bufferLength = 0;
                        break;

                    case ')':
                        if (!isNegative)
                        {
                            throw CreateSyntaxException(text);
                        }
                        ownerEntityName = new string(buffer, 0, bufferLength);
                        bufferLength = 0;
                        break;

                    default:
                        buffer[bufferLength++] = chr;
                        break;
                }
            }

            if (bufferLength > 0)
            {
                if (citeName == null)
                {
                    citeName = new string(buffer, 0, bufferLength);
                }
                else
                {
                    biciteTargetEntityName = new string(buffer, 0, bufferLength);
                }
            }

            if (IsNegative && String.IsNullOrEmpty(ownerEntityName))
            {
                throw CreateSyntaxException(text, Resources.Ex_Ea_Data_Expressive_JoinSegment_RequireOwnerEntityName);
            }
        }

        /// <summary>
        /// 关系片段构造函数（用于内部生成）
        /// </summary>
        /// <param name="isNegative"></param>
        /// <param name="citeName"></param>
        /// <param name="biciteTargetEntityName"></param>
        /// <param name="biciteTargetEntitySn"></param>
        /// <param name="ownerEntityName"></param>
        /// <param name="sicite"></param>
        /// <param name="bicite"></param>
        /// <param name="intCite"></param>
        /// <param name="ownerEntity"></param>
        /// <param name="targetEntity"></param>
        internal JoinSegment(bool isNegative, string citeName, string biciteTargetEntityName, int biciteTargetEntitySn, string ownerEntityName, EntitySicite sicite, EntityBicite bicite, EntityIntCite intCite, Entity ownerEntity, Entity targetEntity)
        {
            this.isNegative = isNegative;
            this.citeName = citeName;
            this.biciteTargetEntityName = biciteTargetEntityName;
            this.biciteTargetEntitySn = biciteTargetEntitySn;
            this.ownerEntityName = isNegative ? ownerEntityName : null;
            this.sicite = sicite;
            this.bicite = bicite;
            this.intCite = intCite;
            this.ownerEntity = ownerEntity;
            this.targetEntity = targetEntity;
        }

        /// <summary>
        /// 关系片段构造函数（用于内部生成）
        /// </summary>
        /// <param name="isNegative"></param>
        /// <param name="joinType"></param>
        /// <param name="citeName"></param>
        /// <param name="biciteTargetEntityName"></param>
        /// <param name="biciteTargetEntitySn"></param>
        /// <param name="ownerEntityName"></param>
        /// <param name="sicite"></param>
        /// <param name="bicite"></param>
        /// <param name="intCite"></param>
        /// <param name="ownerEntity"></param>
        /// <param name="targetEntity"></param>
        internal JoinSegment(bool isNegative, JoinType joinType, string citeName, string biciteTargetEntityName, int biciteTargetEntitySn, string ownerEntityName, EntitySicite sicite, EntityBicite bicite, EntityIntCite intCite, Entity ownerEntity, Entity targetEntity)
        {
            this.isNegative = isNegative;
            this.joinType = joinType;
            this.citeName = citeName;
            this.biciteTargetEntityName = biciteTargetEntityName;
            this.biciteTargetEntitySn = biciteTargetEntitySn;
            this.ownerEntityName = isNegative ? ownerEntityName : null;
            this.sicite = sicite;
            this.bicite = bicite;
            this.intCite = intCite;
            this.ownerEntity = ownerEntity;
            this.targetEntity = targetEntity;
        }

        /// <summary>
        /// 创建语法异常
        /// </summary>
        /// <param name="joinSegmentString"></param>
        private static ExpressiveException CreateSyntaxException(string joinSegmentString)
        {
            return new ExpressiveException(Formatter.String(Resources.Ex_Ea_Data_Expressive_JoinSegment_SyntaxException, joinSegmentString));
        }

        /// <summary>
        /// 创建语法异常
        /// </summary>
        /// <param name="joinSegmentString"></param>
        /// <param name="message"></param>
        private static ExpressiveException CreateSyntaxException(string joinSegmentString, string message)
        {
            return new ExpressiveException(Formatter.String(Resources.Ex_Ea_Data_Expressive_JoinSegment_SyntaxExceptionMessage, joinSegmentString, message));
        }

        #endregion

        #region 基本属性

        /// <summary>
        /// 是否是负向关系
        /// </summary>
        public bool IsNegative
        {
            get { return isNegative; }
            set { isNegative = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinType JoinType
        {
            get { return joinType; }
        }

        /// <summary>
        /// 模型名称
        /// </summary>
        public string CiteName
        {
            get { return citeName; }
            set { citeName = value; }
        }

        /// <summary>
        /// 关系拥有者实体名称
        /// </summary>
        public string OwnerEntityName
        {
            get { return ownerEntityName; }
            set { ownerEntityName = value; }
        }

        /// <summary>
        /// 引用多表实体名称
        /// </summary>
        public string BiciteTargetEntityName
        {
            get { return biciteTargetEntityName; }
            set { biciteTargetEntityName = value; }
        }

        /// <summary>
        /// 引用多表实体序号
        /// </summary>
        public int BiciteTargetEntitySn
        {
            get => biciteTargetEntitySn;
        }

        /// <summary>
        /// 所属序列
        /// </summary>
        public JoinSequence Sequence
        {
            get
            {
                if (sequence == null)
                {
                    throw new ExpressiveException(Resources.Ex_Ea_Data_Expressive_JoinSegment_NotInitialized);
                }
                return sequence;
            }
        }

        /// <summary>
        /// 内部设置值
        /// </summary>
        /// <param name="value"></param>
        internal void SetSequence(JoinSequence value)
        {
#if DEBUG
            Debug.AssertIsNotNull(value);
            Debug.AssertIsNull(sequence);
#endif
            sequence = value;
        }

        /// <summary>
        /// 获取前一个片段
        /// </summary>
        public JoinSegment Previous
        {
            get { return previous ?? (sequence == null ? null : (previous = sequence.FindPrevious(this))); }
        }

        /// <summary>
        /// 根据当前片段在序列中的位置计算出的关系前缀
        /// </summary>
        internal string JoinPrefix
        {
            get { return joinPrefix ?? (joinPrefix = Sequence.ToString(Sequence.IndexOf(this) + 1)); }
        }

        /// <summary>
        /// 是否是未指明引用多表片段
        /// </summary>
        public bool IsPendentBicite
        {
            get { return BiciteTargetEntityName != null && BiciteTargetEntityName.Length == 0; }
        }

        /// <summary>
        /// 关系模型所在的实体
        /// </summary>
        public Entity OwnerEntity
        {
            get { return ownerEntity; }
        }

        /// <summary>
        /// 关系引用指向的实体
        /// </summary>
        public Entity TargetEntity
        {
            get { return targetEntity; }
        }

        /// <summary>
        /// 关系开始实体
        /// </summary>
        public Entity StartEntity
        {
            get { return startEntity; }
        }

        /// <summary>
        /// 关系结束实体
        /// </summary>
        public Entity EndEntity
        {
            get { return IsNegative ? OwnerEntity : TargetEntity; }
        }

        /// <summary>
        /// 主键引用
        /// </summary>
        public EntityIdCite IdCiting
        {
            get { return (EntityIdCite)sicite ?? bicite; }
        }

        /// <summary>
        /// 
        /// </summary>
        public EntitySicite Sicite
        {
            get { return sicite; }
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityBicite Bicite
        {
            get { return bicite; }
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityIntCite IntCite
        {
            get { return intCite; }
        }

        #endregion

        #region 准备计算

        /// <summary>
        /// 准备计算
        /// </summary>
        /// <param name="entityGetter"></param>
        /// <param name="startEntityName"></param>
        private void Prepare(Converter<string, Entity> entityGetter, string startEntityName)
        {
            startEntity = entityGetter(startEntityName);

            if (Previous != null)
            {
                Previous.Prepare(entityGetter, startEntityName);
            }

            if (targetEntity != null)
            {
                return;
            }

            if (IsNegative)
            {
                ownerEntity = entityGetter(OwnerEntityName);
            }
            else
            {
                ownerEntity = Previous == null ? startEntity : Previous.EndEntity;
                ownerEntityName = ownerEntity.Name;
            }

            if (BiciteTargetEntityName != null)
            {
                bicite = ownerEntity.Bicites[CiteName];
                if (BiciteTargetEntityName.Length > 0)
                {
                    targetEntity = entityGetter(BiciteTargetEntityName);
                    biciteTargetEntitySn = targetEntity.Sn;
                }
            }
            else
            {
                if (ownerEntity.Sicites.Contains(CiteName))
                {
                    sicite = ownerEntity.Sicites[CiteName];
                    targetEntity = entityGetter(sicite.TargetEntityName);
                }
                else
                {
                    intCite = ownerEntity.IntCites[CiteName];
                    targetEntity = entityGetter(intCite.TargetEntityName);
                }
            }
        }

        /// <summary>
        /// 准备计算
        /// </summary>
        /// <param name="entityConfigurator"></param>
        /// <param name="startEntityName"></param>
        internal void Prepare(EntityConfigurator entityConfigurator, string startEntityName)
        {
            Prepare(entityConfigurator.Get, startEntityName);
        }

        #endregion

        #region 确保生成Join子句

        /// <summary>
        /// 确保生成Join子句
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="sourcePrefix"></param>
        internal ICriteria EnsureJoinClause(ICriteria criteria, string sourcePrefix)
        {
#if DEBUG
            Debug.AssertIsNotNull(criteria);
#endif
            return InnerEnsureJoinClause(criteria, sourcePrefix);
        }

        /// <summary>
        /// 内部确保生成Join子句
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="sourcePrefix"></param>
        private ICriteria InnerEnsureJoinClause(ICriteria criteria, string sourcePrefix)
        {
            // Join子句已存在
            ICriteria result;
            if (criteria.TryGetJoinedCriteria(sourcePrefix, JoinPrefix, out result))
            {
                return result;
            }

            if (sicite != null)
            {
                return InnerEnsureJoinClauseBySicite(criteria, sourcePrefix);
            }

            if (bicite != null)
            {
                return InnerEnsureJoinClauseByBicite(criteria, sourcePrefix);
            }

            // 非主键引用单表关联
            return InnerEnsureJoinClauseByIntCite(criteria, sourcePrefix);
        }

        /// <summary>
        /// 创建Join子句的连接条件
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <returns></returns>
        internal Expression CreateJoinCondition(string sourcePrefix)
        {
            if (sicite != null)
            {
                return IsNegative
                                  ? CreateNegativeJoinConditionBySicite(sourcePrefix)
                                  : CreatePositiveJoinConditionBySicite(sourcePrefix);
            }

            if (bicite != null)
            {
                return IsNegative
                                  ? CreateNegativeJoinConditionByBicite(sourcePrefix)
                                  : CreatePositiveJoinConditionByBicite(sourcePrefix);
            }

            // 非主键引用单表关联
            return IsNegative
                                  ? CreateNegativeJoinConditionByIntCite(sourcePrefix)
                                  : CreatePositiveJoinConditionByIntCite(sourcePrefix);
        }

        #region Sicite

        /// <summary>
        /// 处理引用单表的Join子句关系序列
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="sourcePrefix"></param>
        private ICriteria InnerEnsureJoinClauseBySicite(ICriteria criteria, string sourcePrefix)
        {
            ICriteria joinCriteria;
            criteria.Join(EndEntity.Name,
                              sourcePrefix,
                              JoinPrefix,
                              IsNegative
                                  ? CreateNegativeJoinConditionBySicite(sourcePrefix)
                                  : CreatePositiveJoinConditionBySicite(sourcePrefix),
                              out joinCriteria);
            return joinCriteria;
        }

        /// <summary>
        /// 针对Sicite的正向连接条件
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <returns></returns>
        private Expression CreatePositiveJoinConditionBySicite(string sourcePrefix)
        {
            return new EqExpression(
                new VariableName(sourcePrefix, JoinPrefix, targetEntity.IdFieldName).CreateVariable(),
                new VariableName(sourcePrefix, Previous?.JoinPrefix, sicite.LocalIdFieldName).CreateVariable());
        }

        /// <summary>
        /// 针对Sicite的负向连接条件
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <returns></returns>
        private Expression CreateNegativeJoinConditionBySicite(string sourcePrefix)
        {
            return new EqExpression(
                new VariableName(sourcePrefix, JoinPrefix, sicite.LocalIdFieldName).CreateVariable(),
                new VariableName(sourcePrefix, Previous?.JoinPrefix, targetEntity.IdFieldName).CreateVariable());
        }

        #endregion

        #region Bicite

        /// <summary>
        /// 处理引用多表的Join子句关系序列
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="sourcePrefix"></param>
        private ICriteria InnerEnsureJoinClauseByBicite(ICriteria criteria, string sourcePrefix)
        {
#if DEBUG
            Debug.AssertIsNotNull(criteria);
#endif

            ICriteria joinCriteria;
            criteria.Join(EndEntity.Name,
                              sourcePrefix,
                              JoinPrefix,
                              IsNegative
                                  ? CreateNegativeJoinConditionByBicite(sourcePrefix)
                                  : CreatePositiveJoinConditionByBicite(sourcePrefix),
                              out joinCriteria);
            return joinCriteria;
        }

        /// <summary>
        /// 针对Bicite的正向连接条件
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <returns></returns>
        private Expression CreatePositiveJoinConditionByBicite(string sourcePrefix)
        {
            EqExpression eq1 = new EqExpression(
                new VariableName(sourcePrefix, JoinPrefix, targetEntity.IdField.Name).CreateVariable(),
                new VariableName(sourcePrefix, Previous == null ? null : Previous.JoinPrefix, bicite.LocalIdFieldName).CreateVariable());
            EqExpression eq2 = new EqExpression(
                new VariableName(sourcePrefix, Previous == null ? null : Previous.JoinPrefix, bicite.LocalTargetFieldName).CreateVariable(),
                ValueExpression.Create(biciteTargetEntitySn));
            return new AndExpression(eq1, eq2);
        }

        /// <summary>
        /// 针对Bicite的负向连接条件
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <returns></returns>
        private Expression CreateNegativeJoinConditionByBicite(string sourcePrefix)
        {
            EqExpression eq1 = new EqExpression(
                new VariableName(sourcePrefix, Previous == null ? null : Previous.JoinPrefix, targetEntity.IdFieldName).CreateVariable(),
                new VariableName(sourcePrefix, JoinPrefix, bicite.LocalIdFieldName).CreateVariable());
            EqExpression eq2 = new EqExpression(
                new VariableName(sourcePrefix, JoinPrefix, bicite.LocalTargetFieldName).CreateVariable(),
                ValueExpression.Create(biciteTargetEntitySn));
            return new AndExpression(eq1, eq2);
        }

        #endregion

        #region IntCite

        /// <summary>
        /// 处理引用单表的Join子句关系序列
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="sourcePrefix"></param>
        private ICriteria InnerEnsureJoinClauseByIntCite(ICriteria criteria, string sourcePrefix)
        {
            ICriteria joinCriteria;
            criteria.Join(EndEntity.Name,
                              sourcePrefix,
                              JoinPrefix,
                              IsNegative
                                  ? CreateNegativeJoinConditionByIntCite(sourcePrefix)
                                  : CreatePositiveJoinConditionByIntCite(sourcePrefix),
                              out joinCriteria);
            return joinCriteria;
        }

        /// <summary>
        /// 针对IntCite的正向连接条件
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <returns></returns>
        private Expression CreatePositiveJoinConditionByIntCite(string sourcePrefix)
        {
            return new EqExpression(
                new VariableName(sourcePrefix, JoinPrefix, targetEntity.IntIdFieldName).CreateVariable(),
                new VariableName(sourcePrefix, Previous?.JoinPrefix, intCite.LocalIdFieldName).CreateVariable());
        }

        /// <summary>
        /// 针对IntCite的负向连接条件
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <returns></returns>
        private Expression CreateNegativeJoinConditionByIntCite(string sourcePrefix)
        {
            return new EqExpression(
                new VariableName(sourcePrefix, JoinPrefix, intCite.LocalIdFieldName).CreateVariable(),
                new VariableName(sourcePrefix, Previous?.JoinPrefix, targetEntity.IntIdFieldName).CreateVariable());
        }

        #endregion

        #endregion

        #region 实体字段获取

        /// <summary>
        /// 实体字段获取
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public EntityField GetField(string fieldName)
        {
            ArgumentValidation.CheckEmpty(nameof(fieldName), fieldName);
            return targetEntity.Fields[fieldName];
        }

        #endregion

        /// <summary>
        /// 获取反转关系片段
        /// </summary>
        /// <returns></returns>
        internal JoinSegment Reverse()
        {
            JoinSegment clone = new JoinSegment();
            clone.joinType = joinType;
            clone.isNegative = !isNegative;
            clone.citeName = citeName;
            clone.biciteTargetEntityName = biciteTargetEntityName;
            clone.ownerEntityName = ownerEntityName;
            clone.bicite = bicite;
            clone.sicite = sicite;
            clone.intCite = intCite;
            clone.targetEntity = targetEntity;
            clone.ownerEntity = ownerEntity;
            return clone;
        }

        /// <summary>
        /// 根据起始数据查询关系片段涉及的所有数据
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="starts"></param>
        /// <param name="orders"></param>
        /// <returns></returns>
        internal List<Edata> Inquiry(IDao dao, ICollection<Edata> starts, OrderCollection orders)
        {
            ArgumentValidation.CheckNull(nameof(dao), dao);

            if (starts.Count == 0)
            {
                return new List<Edata>();
            }

            Prepare(dao.EntityConfigurator, CUtil.First(starts).EntityName);

            ICriteria criteria;
            if (IsNegative)
            {
                criteria = dao.CreateCriteria(ownerEntity.Name, true);
                if (sicite != null)
                {
                    Expression or = null;
                    foreach (Edata d in starts)
                    {
                        or = Expression.Or(VariableExpression.Eq(sicite.LocalIdFieldName, d.Id), or);
                    }
                    criteria.Add(or);
                }
                else if (bicite != null)
                {
                    Expression or = null;
                    foreach (Edata d in starts)
                    {
                        or = Expression.Or(Expression.And(VariableExpression.Eq(bicite.LocalIdFieldName, d.Id),
                                                                     VariableExpression.Eq(bicite.LocalTargetFieldName, d.EntitySn)),
                                                 or);
                    }
                    criteria.Add(or);
                }
            }
            else
            {
                List<Comb> ids = new List<Comb>();
                List<int> intCiteIds = new List<int>();
                Expression or = null;
                foreach (Edata d in starts)
                {
                    if (intCite != null)
                    {
                        int id = d.GetInt32(intCite.LocalIdField);
                        if (!intCiteIds.Contains(id))
                        {
                            intCiteIds.Add(id);
                            or = Expression.Or(VariableExpression.Eq(intCite.LocalIdFieldName, id), or);
                        }
                    }
                    else
                    {
                        DataKey dataKey = ((EntityIdCite) sicite ?? bicite).InternalGetDataKey(d);
                        if (!dataKey.IsEmpty && !ids.Contains(dataKey.Id))
                        {
                            ids.Add(dataKey.Id);
                            or = Expression.Or(VariableExpression.Eq(targetEntity.IdField.Name, dataKey.Id), or);
                        }
                    }
                }

                if (or == null)
                {
                    return new List<Edata>();
                }

                criteria = dao.CreateCriteria(targetEntity.Name, true);
                criteria.Add(or);
            }

            // 加入查询排序条件
            if (orders != null)
            {
                foreach (Order order in orders)
                {
                    criteria.AddOrder(order);
                }
            }

            return criteria.List();
        }

        /// <summary>
        /// 根据起始数据查询关系片段涉及的所有数据
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="start"></param>
        /// <param name="orders"></param>
        /// <returns></returns>
        internal List<Edata> Inquiry(IDao dao, Edata start, OrderCollection orders)
        {
            ArgumentValidation.CheckNull(nameof(dao), dao);

            //Prepare(dao.EntityConfigurator, start.EntityName);

            ICriteria criteria;
            if (IsNegative)
            {
                criteria = dao.CreateCriteria(ownerEntity.Name, true);
                if (sicite != null)
                {
                    criteria.Add(VariableExpression.Eq(sicite.LocalIdFieldName, start.Id));
                }
                else if (bicite != null)
                {
                    criteria.Add(Expression.And(VariableExpression.Eq(bicite.LocalIdFieldName, start.Id),
                                                VariableExpression.Eq(bicite.LocalTargetFieldName, start.EntitySn)));
                }
            }
            else
            {
                Expression condition = null;
                if (intCite != null)
                {
                    int id = start.GetInt32(intCite.LocalIdField);
                    condition = VariableExpression.Eq(intCite.LocalIdFieldName, id);
                }
                else
                {
                    DataKey dataKey = ((EntityIdCite)sicite ?? bicite).InternalGetDataKey(start);
                    if (!dataKey.IsEmpty)
                    {
                        condition = VariableExpression.Eq(targetEntity.IdField.Name, dataKey.Id);
                    }
                }

                if (condition == null)
                {
                    return new List<Edata>();
                }

                criteria = dao.CreateCriteria(targetEntity.Name, true).Add(condition);
            }

            // 加入查询排序条件
            if (orders != null)
            {
                foreach (Order order in orders)
                {
                    criteria.AddOrder(order);
                }
            }

            return criteria.List();
        }

        /// <summary>
        /// 指定的关系片段是否是当前片段的反向片段
        /// </summary>
        /// <param name="segment"></param>
        /// <returns></returns>
        public bool IsOpposite(JoinSegment segment)
        {
            ArgumentValidation.CheckNull(nameof(segment), segment);
            return (IsNegative ^ segment.IsNegative)
                     && CiteName == segment.CiteName
                     && BiciteTargetEntityName == segment.BiciteTargetEntityName;
        }

        /// <summary>
        /// 获取数据键
        /// </summary>
        /// <param name="dataIslandData"></param>
        /// <returns></returns>
        public DataKey GetDataKey(DataIslandData dataIslandData)
        {
            ArgumentValidation.CheckNull(nameof(dataIslandData), dataIslandData);
            if (Sicite != null)
            {
                object dataId = dataIslandData[Sicite.LocalIdFieldName];
                if (dataId == null)
                {
                    return DataKey.Empty;
                }
                return new DataKey(Sicite.TargetEntity.Sn, (Comb)dataId);
            }
            else if (Bicite != null)
            {
                object dataSn = dataIslandData[Bicite.LocalTargetFieldName];
                object dataId = dataIslandData[Bicite.LocalIdFieldName];
                if (dataSn == null || dataId == null)
                {
                    return DataKey.Empty;
                }
                return new DataKey((int)dataSn, (Comb)dataId);
            }
            return DataKey.Empty;
        }

        /// <summary>
        /// 获取数据键
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public DataKey GetDataKey(Edata data)
        {
            ArgumentValidation.CheckNull(nameof(data), data);
            if (Sicite != null)
            {
                return data.GetDataKey(Sicite);
            }
            else if (Bicite != null)
            {
                return data.GetDataKey(Bicite);
            }
            throw new NotSupportedException($"This join segment \"{ToString()}\" isn't either sicite or bicite.");
        }

        /// <summary>
        /// 获取数据键
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public DataIntKey GetDataIntKey(Edata data)
        {
            ArgumentValidation.CheckNull(nameof(data), data);
            if (IntCite != null)
            {
                return data.GetDataIntKey(IntCite);
            }
            throw new NotSupportedException($"This join segment \"{ToString()}\" isn't int cite.");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            StringBuilder builder = new StringBuilder()
                .Append(IsNegative ? NEGATIVE_SYMBOL_CHAR : POSITIVE_SYMBOL_CHAR);
            switch (JoinType)
            {
                case JoinType.InnerJoin:
                    break;

                case JoinType.LeftOuterJoin:
                    builder.Append(LEFT_JOIN_CHAR).Append("!");
                    break;

                case JoinType.RightOuterJoin:
                    builder.Append(RIGHT_JOIN_CHAR).Append("!");
                    break;

                case JoinType.FullJoin:
                    builder.Append(FULL_JOIN_CHAR).Append("!");
                    break;
            }

            builder.Append(CiteName);
            if (BiciteTargetEntityName != null)
            {
                builder.Append("#").Append(BiciteTargetEntityName);
            }
            if (!String.IsNullOrEmpty(OwnerEntityName) && IsNegative)
            {
                builder.Append("(").Append(OwnerEntityName).Append(")");
            }

            return builder.ToString();
        }

        #region 搜索所有候选关系片段

        /// <summary>
        /// 搜索所有符合条件的候选关系片段
        /// </summary>
        /// <param name="entityConfigurator"></param>
        /// <param name="entityName"></param>
        /// <param name="includeLeft"></param>
        /// <returns></returns>
        internal static List<JoinSegment> FindCandidates(EntityConfigurator entityConfigurator, string entityName, bool includeLeft)
        {
            Entity current = entityConfigurator.Get(entityName);

            List<JoinSegment> results = new List<JoinSegment>();

            // 引用单表正向关联
            foreach (EntitySicite sicite in current.Sicites)
            {
                results.Add(new JoinSegment(false, sicite.Name, null, 0, null, sicite, null, null, sicite.Parent, sicite.TargetEntity));
                if (includeLeft)
                {
                    results.Add(new JoinSegment(false, JoinType.LeftOuterJoin, sicite.Name, null, 0, null, sicite, null, null, sicite.Parent, sicite.TargetEntity));
                }
            }

            // 引用多表正向关联
            foreach (EntityBicite bicite in current.Bicites)
            {
                foreach (EntityBiciteItem biciteItem in bicite.Items)
                {
                    results.Add(new JoinSegment(false, bicite.Name, biciteItem.TargetEntityName, biciteItem.TargetEntity.Sn, null, null, bicite, null, bicite.Parent, biciteItem.TargetEntity));
                    if (includeLeft)
                    {
                        results.Add(new JoinSegment(false, JoinType.LeftOuterJoin, bicite.Name, biciteItem.TargetEntityName, biciteItem.TargetEntity.Sn, null, null, bicite, null, bicite.Parent, biciteItem.TargetEntity));
                    }
                }
            }

            // 非主键引用单表正向关联
            foreach (EntityIntCite intCite in current.IntCites)
            {
                results.Add(new JoinSegment(false, intCite.Name, null, 0, null, null, null, intCite, intCite.Parent, intCite.TargetEntity));
                if (includeLeft)
                {
                    results.Add(new JoinSegment(false, JoinType.LeftOuterJoin, intCite.Name, null, 0, null, null, null, intCite, intCite.Parent, intCite.TargetEntity));
                }
            }

            // 子表反向关联（放在所有反向关联的前面），
            // 在统一计算反向关联时单独排除子表反向关联。
            List<string> subtableExcludes = new List<string>();
            foreach (EntityChild child in current.Children)
            {
                JoinSegment segment = new JoinSegment(true, child.ChildSiciteName, null, 0, child.ChildEntityName, child.ChildSicite, null, null, child.ChildEntity, child.Parent);
                results.Add(segment);
                subtableExcludes.Add(segment.ToString());
                if (includeLeft)
                {
                    JoinSegment leftSegment = new JoinSegment(true, JoinType.LeftOuterJoin, child.ChildSiciteName, null, 0, child.ChildEntityName, child.ChildSicite, null, null, child.ChildEntity, child.Parent);
                    results.Add(leftSegment);
                    subtableExcludes.Add(leftSegment.ToString());
                }
            }

            // 其它反向关联
            foreach (Entity entity in entityConfigurator.Entities)
            {
                // 引用单表
                foreach (EntitySicite sicite in entity.Sicites)
                {
                    if (sicite.TargetEntityName == current.Name)
                    {
                        JoinSegment segment = new JoinSegment(true, sicite.Name, null, 0, entity.Name, null, null, null, sicite.Parent, sicite.TargetEntity);
                        if (!subtableExcludes.Contains(segment.ToString()))
                        {
                            results.Add(segment);
                        }
                        if (includeLeft)
                        {
                            JoinSegment leftSegment = new JoinSegment(true, JoinType.LeftOuterJoin, sicite.Name, null, 0, entity.Name, null, null, null, sicite.Parent, sicite.TargetEntity);
                            if (!subtableExcludes.Contains(leftSegment.ToString()))
                            {
                                results.Add(leftSegment);
                            }
                        }
                    }
                }

                // 整数引用单表
                foreach (EntityIntCite intCite in entity.IntCites)
                {
                    if (intCite.TargetEntityName == current.Name)
                    {
                        results.Add(new JoinSegment(true, intCite.Name, null, 0, entity.Name, null, null, intCite, intCite.Parent, intCite.TargetEntity));
                        if (includeLeft)
                        {
                            results.Add(new JoinSegment(true, JoinType.LeftOuterJoin, intCite.Name, null, 0, entity.Name, null, null, intCite, intCite.Parent, intCite.TargetEntity));
                        }
                    }
                }

                // 引用多表
                foreach (EntityBicite bicite in entity.Bicites)
                {
                    EntityBiciteItem biciteItem;
                    if (bicite.Items.TryGet(current.Name, out biciteItem))
                    {
                        results.Add(new JoinSegment(true, bicite.Name, biciteItem.TargetEntityName, biciteItem.TargetEntity.Sn, entity.Name, null, bicite, null, bicite.Parent, biciteItem.TargetEntity));
                        if (includeLeft)
                        {
                            results.Add(new JoinSegment(true, JoinType.LeftOuterJoin, bicite.Name, biciteItem.TargetEntityName, biciteItem.TargetEntity.Sn, entity.Name, null, bicite, null, bicite.Parent, biciteItem.TargetEntity));
                        }
                    }
                }
            }

            return results;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JoinSequence ToSequence()
        {
            return new JoinSequence(this);
        }

        /// <summary>
        /// 克隆片段
        /// </summary>
        /// <returns></returns>
        public JoinSegment Clone()
        {
            JoinSegment clone = new JoinSegment();
            clone.joinType = joinType;
            clone.isNegative = isNegative;
            clone.citeName = citeName;
            clone.biciteTargetEntityName = biciteTargetEntityName;
            clone.ownerEntityName = ownerEntityName;
            clone.bicite = bicite;
            clone.biciteTargetEntitySn = biciteTargetEntitySn;
            clone.sicite = sicite;
            clone.intCite = intCite;
            clone.targetEntity = targetEntity;
            clone.ownerEntity = ownerEntity;
            return clone;
        }

        #region 正向关系

        /// <summary>
        /// 正向关系
        /// </summary>
        /// <param name="siciteName"></param>
        /// <returns></returns>
        public static string Positive(string siciteName)
        {
            return Positive(siciteName, false);
        }

        /// <summary>
        /// 正向关系
        /// </summary>
        /// <param name="siciteName"></param>
        /// <param name="withBracket"></param>
        /// <returns></returns>
        public static string Positive(string siciteName, bool withBracket)
        {
            return withBracket
                         ? string.Concat("[+", siciteName, "]")
                         : string.Concat("+", siciteName);
        }

        /// <summary>
        /// 正向关系
        /// </summary>
        /// <param name="biciteName"></param>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        public static string Positive(string biciteName, string targetEntityName)
        {
            return string.Concat(POSITIVE_SYMBOL, biciteName, "#", targetEntityName);
        }

        /// <summary>
        /// 正向关系
        /// </summary>
        /// <param name="sicite"></param>
        /// <returns></returns>
        public static JoinSegment Positive(EntitySicite sicite)
        {
            return new JoinSegment(false, sicite.Name, null, 0, null, sicite, null, null, sicite.Parent, sicite.TargetEntity);
        }

        /// <summary>
        /// 正向关系
        /// </summary>
        /// <param name="biciteItem"></param>
        /// <returns></returns>
        public static JoinSegment Positive(EntityBiciteItem biciteItem)
        {
            return new JoinSegment(false, biciteItem.Parent.Name, biciteItem.TargetEntityName, biciteItem.TargetEntity.Sn, null, null, biciteItem.Parent, null, biciteItem.Parent.Parent, biciteItem.TargetEntity);
        }

        /// <summary>
        /// 正向关系
        /// </summary>
        /// <param name="intCite"></param>
        /// <returns></returns>
        public static JoinSegment Positive(EntityIntCite intCite)
        {
            return new JoinSegment(false, intCite.Name, null, 0, null, null, null, intCite, intCite.Parent, intCite.TargetEntity);
        }

        /// <summary>
        /// 正向关系
        /// </summary>
        /// <param name="singleCite"></param>
        /// <returns></returns>
        public static JoinSegment Positive(IEntitySingleCite singleCite)
        {
            if (singleCite is EntitySicite sicite)
            {
                return Positive(sicite);
            }
            else
            {
                return Positive((EntityIntCite)singleCite);
            }
        }

        #endregion

        #region 负向关系

        /// <summary>
        /// 负向关系
        /// </summary>
        /// <param name="siciteName"></param>
        /// <param name="ownerEntityName"></param>
        /// <returns></returns>
        public static string Negative(string siciteName, string ownerEntityName)
        {
            ArgumentValidation.CheckNull(nameof(siciteName), siciteName);
            ArgumentValidation.CheckNull(nameof(ownerEntityName), ownerEntityName);
            return string.Concat("-", siciteName, "(", ownerEntityName, ")");
        }

        /// <summary>
        /// 负向关系
        /// </summary>
        /// <param name="biciteName"></param>
        /// <param name="targetEntityName"></param>
        /// <param name="ownerEntityName"></param>
        /// <returns></returns>
        public static string Negative(string biciteName, string targetEntityName, string ownerEntityName)
        {
            ArgumentValidation.CheckNull(nameof(biciteName), biciteName);
            ArgumentValidation.CheckNull(nameof(targetEntityName), targetEntityName);
            ArgumentValidation.CheckNull(nameof(ownerEntityName), ownerEntityName);
            return string.Concat("-", biciteName, "#", targetEntityName, "(", ownerEntityName, ")");
        }

        /// <summary>
        /// 负向关系
        /// </summary>
        /// <param name="sicite"></param>
        /// <returns></returns>
        public static JoinSegment Negative(EntitySicite sicite)
        {
            ArgumentValidation.CheckNull(nameof(sicite), sicite);
            return new JoinSegment(true, sicite.Name, null, 0, sicite.Parent.Name, sicite, null, null, sicite.Parent, sicite.TargetEntity);
        }

        /// <summary>
        /// 负向关系
        /// </summary>
        /// <param name="biciteItem"></param>
        /// <returns></returns>
        public static JoinSegment Negative(EntityBiciteItem biciteItem)
        {
            ArgumentValidation.CheckNull(nameof(biciteItem), biciteItem);
            return new JoinSegment(true, biciteItem.Parent.Name, biciteItem.TargetEntityName, biciteItem.TargetEntity.Sn, biciteItem.Parent.Parent.Name, null, biciteItem.Parent, null, biciteItem.Parent.Parent, biciteItem.TargetEntity);
        }

        /// <summary>
        /// 负向关系
        /// </summary>
        /// <param name="intCite"></param>
        /// <returns></returns>
        public static JoinSegment Negative(EntityIntCite intCite)
        {
            ArgumentValidation.CheckNull(nameof(intCite), intCite);
            return new JoinSegment(true, intCite.Name, null, 0, intCite.Parent.Name, null, null, intCite, intCite.Parent, intCite.TargetEntity);
        }

        #endregion
    }
}
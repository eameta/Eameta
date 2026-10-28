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
using Ea.Data.Properties;
using Ea.Expressive;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 关系序列（包含零个或多个关系片段）
    /// </summary>
    public sealed class JoinSequence : IEnumerable<JoinSegment>
    {
        private readonly Entity startEntity;
        private readonly List<JoinSegment> segments = new List<JoinSegment>();
        private readonly bool isRadiant;

        private string toStringCache;

        /// <summary>
        /// 空关系序列
        /// </summary>
        /// <param name="startEntity"></param>
        public JoinSequence(Entity startEntity)
        {
            ArgumentValidation.CheckNull(nameof(startEntity), startEntity);
            this.startEntity = startEntity;
        }

        /// <summary>
        /// 内部使用的快速创建方法
        /// </summary>
        /// <param name="entityConfigurator"></param>
        /// <param name="startEntityName"></param>
        /// <param name="enumerable"></param>
        private JoinSequence(EntityConfigurator entityConfigurator, string startEntityName, IEnumerable<JoinSegment> enumerable)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);

            foreach (JoinSegment segment in enumerable)
            {
#if DEBUG
                Debug.AssertIsNotNull(segment);
#endif
                segments.Add(segment);
                segment.SetSequence(this);
            }

            if (IsEmpty)
            {
                ArgumentValidation.CheckNull(nameof(entityConfigurator), entityConfigurator);
                startEntity = entityConfigurator.Get(startEntityName);
                return;
            }

            // 内部创建无需重复进行准备计算的情况
            if (entityConfigurator != null)
            {
                Last.Prepare(entityConfigurator, startEntityName);
            }
            startEntity = First.StartEntity;

            isRadiant = CalculateRadiant();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="segments"></param>
        internal JoinSequence(params JoinSegment[] segments)
            : this(null, null, CloneSegments(segments))
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="segments"></param>
        /// <returns></returns>
        private static IEnumerable<JoinSegment> CloneSegments(JoinSegment[] segments)
        {
            int length = segments.Length;
            JoinSegment[] clones = new JoinSegment[length];
            for(int i = 0; i < length; i++)
            {
                clones[i] = segments[i].Clone();
            }
            return clones;
        }

        /// <summary>
        /// 
        /// </summary>
        public Entity StartEntity
        {
            get { return startEntity; }
        }

        /// <summary>
        /// 片段数
        /// </summary>
        public int Count
        {
            get { return segments.Count; }
        }

        /// <summary>
        /// 是否为空
        /// </summary>
        public bool IsEmpty
        {
            get { return segments.Count == 0; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public JoinSegment this[int index]
        {
            get { return segments[index]; }
        }

        /// <summary>
        /// 是否负向关系(只要有一个片段为负向，此序列即为负向)
        /// </summary>
        public bool IsNegative
        {
            get
            {
                foreach (JoinSegment segment in segments)
                {
                    if (segment.IsNegative)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        /// <summary>
        /// 判断当前关系是否是发散关系
        /// </summary>
        /// <returns></returns>
        public bool IsRadiant
        {
            get { return isRadiant; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private bool CalculateRadiant()
        {
            if (!IsNegative)
            {
                return false;
            }

            foreach (JoinSegment segment in segments)
            {
                if (!segment.IsNegative || (segment.IdCiting is EntitySicite && segment.Sicite.IsOneToOneJoin))
                {
                    continue;
                }
                return true;
            }

            return false;
        }

        /// <summary>
        /// 第一个片段
        /// </summary>
        public JoinSegment First
        {
            get { return segments.Count > 0 ? segments[0] : null; }
        }

        /// <summary>
        /// 最后一个片段
        /// </summary>
        public JoinSegment Last
        {
            get { return segments.Count > 0 ? segments[^1] : null; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Entity EndEntity
        {
            get { return Last != null ? Last.EndEntity : StartEntity; }
        }

        /// <summary>
        /// 片段索引位置
        /// </summary>
        /// <param name="segment"></param>
        /// <returns></returns>
        internal int IndexOf(JoinSegment segment)
        {
            return segments.IndexOf(segment);
        }

        /// <summary>
        /// 获取前一个片段，找不到时返回空
        /// </summary>
        /// <param name="segment"></param>
        /// <returns></returns>
        internal JoinSegment FindPrevious(JoinSegment segment)
        {
            ArgumentValidation.CheckNull(nameof(segment), segment);
            int index = segments.IndexOf(segment);
            return index > 0 ? segments[index - 1] : null;
        }

        /// <summary>
        /// 获取后一个片段，找不到时返回空
        /// </summary>
        /// <param name="segment"></param>
        /// <returns></returns>
        internal JoinSegment FindNext(JoinSegment segment)
        {
            ArgumentValidation.CheckNull(nameof(segment), segment);
            int index = segments.IndexOf(segment);
            if (index >= 0 && index < segments.Count - 1)
            {
                return segments[index + 1];
            }
            return null;
        }

        /// <summary>
        /// 获取子序列
        /// </summary>
        /// <param name="start"></param>
        /// <returns></returns>
        public JoinSequence Subsequence(int start)
        {
            return Subsequence(start, Count - start);
        }

        /// <summary>
        /// 获取子序列
        /// </summary>
        /// <param name="start"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public JoinSequence Subsequence(int start, int length)
        {
            ArgumentValidation.CheckRange(nameof(start), start, 0, Count - 1);
            ArgumentValidation.CheckRange(nameof(length), length, 0, Count - start);

            // 特殊处理空序列的情况
            if (length == 0)
            {
                JoinSegment firstSegment = segments[start];
                return new JoinSequence(firstSegment.StartEntity);
            }

            JoinSegment[] subsegments = new JoinSegment[length];
            for (int i = 0; i < length; i++)
            {
                subsegments[i] = segments[i + start].Clone();
            }
            return new JoinSequence(null, null, subsegments);
        }

        /// <summary>
        /// 减少第一个关系片段，返回结果
        /// </summary>
        /// <returns></returns>
        public JoinSequence TrimStart()
        {
            switch (Count)
            {
                case 0:
                    throw new ExpressiveException(Resources.Ex_Ea_Data_Expressive_JoinSequence_TrimFailed);
                case 1:
                    return Subsequence(0, 0);
            }
            return Subsequence(1, Count - 1);
        }

        /// <summary>
        /// 减少最后一个关系片段，返回结果
        /// </summary>
        /// <returns></returns>
        public JoinSequence TrimEnd()
        {
            if (Count == 0)
            {
                throw new ExpressiveException(Resources.Ex_Ea_Data_Expressive_JoinSequence_TrimFailed);
            }
            return Subsequence(0, Count - 1);
        }

        /// <summary>
        /// 反转关系序列
        /// </summary>
        /// <returns></returns>
        public JoinSequence Reverse()
        {
            int segmentCount = Count;
            if (segmentCount == 0)
            {
                return new JoinSequence(StartEntity);
            }

            JoinSegment[] reverseSegments = new JoinSegment[segmentCount];
            for (int i = segmentCount - 1; i >= 0; i--)
            {
                reverseSegments[segmentCount - i - 1] = segments[i].Reverse();
            }
            return new JoinSequence(null, null, reverseSegments);
        }

        /// <summary>
        /// 确保关系序列涉及到的所有连接子句都已经产生
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="sourcePrefix"></param>
        /// <returns></returns>
        public ICriteria EnsureJoinCriteria(ICriteria criteria, string sourcePrefix)
        {
            /*
             * 关系序列生成JOIN子句的化简处理。
             * 相邻两个片段如果符合下列条件者，应只生成一个JOIN子句：
             * 1. 正向关联紧接着一个反向关联；
             * 2. 正反向关联的目标匹配；
             * 化简方式：
             */

            /*
             * 对于不限定引用表的引用多表关联的方式，必须符合化简方式，
             * 因为中间表无法确定，必须跳过该表。
             * 结对关系片段化简会产生另外一个问题，即应限制结对的两个片段关系对应的字段值不能为空，
             * 因为如果为空的话，空对空也是一种直接的关联，这就可能造成查询出的记录数大于预期。
             * 如果不进行化简，则因为根本不存在标识为空的数据，也就不会发生错误。
             * 这可能也是数据库提供空值的一个原因吧（数据库中的空值不等于空值）。
             */

            ICriteria joinCriteria = null;

            int count = segments.Count;
            int lastButOne = count - 1;
            for (int i = 0; i < count; i++)
            {
                JoinSegment segment = segments[i];
                if (i < lastButOne && !segment.IsNegative)
                {
                    // 获取下一个片段
                    JoinSegment next = segments[i + 1];
                    // 处理关系化简的情况
                    if (next.IsNegative && EnsureCoupleJoinCriteria(criteria, sourcePrefix, segment, next, out joinCriteria))
                    {
                        i++;
                        continue;
                    }
                }

                joinCriteria = segment.EnsureJoinClause(criteria, sourcePrefix);
            }

            return joinCriteria;
        }

        #region 确保结对关系片段的Join子句生成（不符合结对条件时不生成，返回false）

        /// <summary>
        /// 
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="previous"></param>
        /// <param name="current"></param>
        /// <param name="joinCriteria"></param>
        /// <returns></returns>
        private static bool EnsureCoupleJoinCriteria(ICriteria criteria, string sourcePrefix, JoinSegment previous, JoinSegment current, out ICriteria joinCriteria)
        {
            // 判断两个片段的引用目标是否匹配
            if (previous.IdCiting != null && !previous.IdCiting.HasSameTarget(current.IdCiting))
            {
                joinCriteria = null;
                return false;
            }

            if (previous.IntCite != null && previous.IntCite.TargetEntityName != current.IntCite.TargetEntityName)
            {
                joinCriteria = null;
                return false;
            }

            // 已生成Join子句，无需重复生成
            if (criteria.TryGetJoinedCriteria(sourcePrefix, current.JoinPrefix, out joinCriteria))
            {
                return true;
            }

            // 四种情况：Sicite->Sicite，Sicite->Bicite，Bicite->Sicite，Bicite->Bicite
            // 获取Join连接条件，这里的连接条件都必须加上非空判断
            Expression joinCondition;
            if (previous.IdCiting is EntitySicite)
            {
                if (current.IdCiting is EntitySicite)
                {
                    // Sicite -> Sicite
                    joinCondition = CreateCoupleJoinConditionOfForeignToForeign(sourcePrefix, previous, current);
                }
                else
                {
                    // Sicite -> Bicite
                    joinCondition = CreateCoupleJoinConditionOfForeignToRef(sourcePrefix, previous, current);
                }
            }
            else
            {
                if (current.IdCiting is EntitySicite)
                {
                    // Bicite -> Sicite
                    joinCondition = CreateCoupleJoinConditionOfRefToForeign(sourcePrefix, previous, current);
                }
                else
                {
                    // Bicite -> Bicite
                    // 可化简的一对引用多表关系都不能限定引用目标
                    if (previous.IsPendentBicite && current.IsPendentBicite)
                    {
                        joinCondition = CreateCoupleJoinConditionOfRefToRef(sourcePrefix, previous, current);
                    }
                    else
                    {
                        joinCriteria = null;
                        return false;
                    }
                }
            }

            // 加上非空判断，因为直连可能会把空值与空值相连
            VariableExpression idField = previous.Previous == null
                                                      ? new VariableName(sourcePrefix, null, previous.IdCiting.LocalIdField.Name).CreateVariable()
                                                      : new VariableName(sourcePrefix, previous.Previous.JoinPrefix, previous.IdCiting.LocalIdField.Name).CreateVariable();
            joinCondition = Expression.And(joinCondition, new NeExpression(idField, ValueExpression.Create(Comb.Empty)));

            criteria.Join(current.EndEntity.Name, sourcePrefix, current.JoinPrefix, joinCondition, out joinCriteria);
            return true;
        }

        #region 获取结对关系的连接条件

        /// <summary>
        /// 获取Sicite -> Sicite的结对关系连接条件
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="previous"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        private static Expression CreateCoupleJoinConditionOfForeignToForeign(string sourcePrefix, JoinSegment previous, JoinSegment current)
        {
            return new EqExpression(
                new VariableName(sourcePrefix, current.JoinPrefix, current.IdCiting.LocalIdField.Name).CreateVariable(),
                new VariableName(sourcePrefix, previous.Previous == null ? null : previous.Previous.JoinPrefix, previous.IdCiting.LocalIdField.Name).CreateVariable());
        }

        /// <summary>
        /// 获取Sicite -> Bicite的结对关系连接条件
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="previous"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        private static Expression CreateCoupleJoinConditionOfForeignToRef(string sourcePrefix, JoinSegment previous, JoinSegment current)
        {
            EqExpression eq1 = new EqExpression(
                new VariableName(sourcePrefix, current.JoinPrefix, current.IdCiting.LocalIdField.Name).CreateVariable(),
                new VariableName(sourcePrefix, previous.Previous == null ? null : previous.Previous.JoinPrefix, previous.IdCiting.LocalIdField.Name).CreateVariable());
            EqExpression eq2 = new EqExpression(
                new VariableName(sourcePrefix, current.JoinPrefix, current.Bicite.LocalTargetField.Name).CreateVariable(),
                ValueExpression.Create(previous.Sicite.TargetEntity.Sn));
            return new AndExpression(eq1, eq2);
        }

        /// <summary>
        /// 获取Bicite -> Sicite的结对关系连接条件
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="previous"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        private static Expression CreateCoupleJoinConditionOfRefToForeign(string sourcePrefix, JoinSegment previous, JoinSegment current)
        {
            EqExpression eq1 = new EqExpression(
                new VariableName(sourcePrefix, current.JoinPrefix, current.IdCiting.LocalIdField.Name).CreateVariable(),
                new VariableName(sourcePrefix, previous.Previous == null ? null : previous.Previous.JoinPrefix, previous.IdCiting.LocalIdField.Name).CreateVariable());
            EqExpression eq2 = new EqExpression(
                ValueExpression.Create(current.Sicite.TargetEntity.Sn),
                new VariableName(sourcePrefix, previous.Previous == null ? null : previous.Previous.JoinPrefix, previous.Bicite.LocalTargetField.Name).CreateVariable());
            return new AndExpression(eq1, eq2);
        }

        /// <summary>
        /// 获取Bicite -> Bicite的结对关系连接条件
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="previous"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        private static Expression CreateCoupleJoinConditionOfRefToRef(string sourcePrefix, JoinSegment previous, JoinSegment current)
        {
            EqExpression eq1 = new EqExpression(
                new VariableName(sourcePrefix, current.JoinPrefix, current.IdCiting.LocalIdField.Name).CreateVariable(),
                new VariableName(sourcePrefix, previous.Previous == null ? null : previous.Previous.JoinPrefix, previous.IdCiting.LocalIdField.Name).CreateVariable());
            EqExpression eq2 = new EqExpression(
                new VariableName(sourcePrefix, current.JoinPrefix, current.Bicite.LocalTargetField.Name).CreateVariable(),
                new VariableName(sourcePrefix, previous.Previous == null ? null : previous.Previous.JoinPrefix, previous.Bicite.LocalTargetField.Name).CreateVariable());
            return new AndExpression(eq1, eq2);
        }

        #endregion

        #endregion

        #region 查询数据

        /// <summary>
        /// 查询第一个数据，找不到时返回空
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="start"></param>
        /// <param name="orders"></param>
        /// <returns></returns>
        public Edata InquiryFirst(IRunningContext runningContext, Edata start, OrderCollection orders)
        {
            if (IsEmpty)
            {
                return start;
            }

            List<Edata> results = Inquiry(runningContext.Actuator<IDao>(), start, orders);
            return results.Count == 0 ? null : results[0];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="start"></param>
        /// <param name="orders"></param>
        /// <returns></returns>
        public List<Edata> Inquiry(IRunningContext runningContext, Edata start, OrderCollection orders)
        {
            return IsEmpty ? start.ToList() : Inquiry(runningContext.Actuator<IDao>(), start, orders);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="start"></param>
        /// <param name="orders"></param>
        /// <returns></returns>
        public List<Edata> Inquiry(IDao dao, Edata start, OrderCollection orders)
        {
            // 一层简化计算
            if (Count == 1)
            {
                return First.Inquiry(dao, start.ToList(), orders);
            }

            JoinSequence reverse = Reverse();
            JoinSegment lastSegment = reverse.Last;
            ICriteria criteria = dao.CreateCriteria(reverse.EndEntity.Name);
            if (lastSegment.IsNegative)
            {
                if (lastSegment.IdCiting != null)
                {
                    criteria.Add(lastSegment.IdCiting.BuildEq(String.Empty, reverse.ToString(), start.GetDataKey(lastSegment.IdCiting)));
                }
                else
                {
                    criteria.Add(lastSegment.IntCite.BuildEq(String.Empty, reverse.ToString(), start.GetInt32(lastSegment.IntCite.LocalIdField)));
                }
            }
            else
            {
                criteria.Add(new EqExpression(new VariableExpression(new VariableName(String.Empty, reverse.ToString(), start.Entity.IdFieldName)), new CombExpression(start.Id)));                
            }

            if (orders != null)
            {
                criteria.AddOrder(orders);
            }

            return criteria.List();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="start"></param>
        /// <returns></returns>
        public DataKey GetDataKey(IRunningContext runningContext, Edata start)
        {
            if (IsEmpty)
            {
                return start.DataKey;
            }

            DataKey startKey = start.DataKey;
            Edata currentData = null;
            foreach(JoinSegment joinSegment in this)
            {
                if (joinSegment.IsNegative || joinSegment.IntCite != null)
                {
                    throw new NotSupportedException($"JoinSquence \"{Inspect()}\" not support \"{nameof(GetDataKey)}\".");
                }

                if (currentData == null)
                {
                    currentData = start;
                }
                else
                {
                    currentData = Data.Inquiry.Get(runningContext, startKey);
                }
                startKey = currentData.GetDataKey(joinSegment.IdCiting);
            }

            return startKey;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public JoinSegment[] ToSegments()
        {
            return segments.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            JoinSequence joinSequence = obj as JoinSequence;
            return joinSequence != null && Equals(this, joinSequence);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            int hashCode = StartEntity.Name.GetHashCode();
            return ToString().GetHashCode() ^ hashCode;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="arg1"></param>
        /// <param name="arg2"></param>
        /// <returns></returns>
        public static bool Equals(JoinSequence arg1, JoinSequence arg2)
        {
            return ReferenceEquals(arg1, arg2) || (arg1 is object && arg2 is object && arg1.StartEntity.Name == arg2.StartEntity.Name && arg1.ToString() == arg2.ToString());
        }

        /// <summary>
        /// 重载操作符==
        /// </summary>
        /// <param name="op1"></param>
        /// <param name="op2"></param>
        /// <returns></returns>
        public static bool operator ==(JoinSequence op1, JoinSequence op2)
        {
            return Equals(op1, op2);
        }

        /// <summary>
        /// 重载操作符!=
        /// </summary>
        /// <param name="op1"></param>
        /// <param name="op2"></param>
        /// <returns></returns>
        public static bool operator !=(JoinSequence op1, JoinSequence op2)
        {
            return !Equals(op1, op2);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Inspect()
        {
            return StartEntity.Name + "/" + ToString();
        }

        #region ToString

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return toStringCache ?? (toStringCache = ToString(segments.Count));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        internal string ToString(int length)
        {
            ArgumentValidation.CheckRange("length", length, 0, segments.Count);

            switch (length)
            {
                case 0:
                    return String.Empty;
                case 1:
                    return segments[0].ToString();
            }

            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < length; i++)
            {
                builder.Append(segments[i].ToString());
            }
            return builder.ToString();
        }

        #endregion

        #region 静态方法

        #region 分析文本为关系序列

        /// <summary>
        /// 尝试分析文本为关系序列
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="startEntityName"></param>
        /// <param name="text"></param>
        /// <param name="joinSequence"></param>
        /// <returns></returns>
        public static bool TryParse(IRunningContext runningContext, string startEntityName, string text, out JoinSequence joinSequence)
        {
            ArgumentValidation.CheckNull("runningContext", runningContext);
            ArgumentValidation.CheckEmpty("startEntityName", startEntityName);
            if (String.IsNullOrEmpty(text))
            {
                joinSequence = new JoinSequence(runningContext.Service<IEntityService>().Get(startEntityName));
                return true;
            }

            char firstChar = text[0];
            if (firstChar != JoinSegment.POSITIVE_SYMBOL_CHAR && firstChar != JoinSegment.NEGATIVE_SYMBOL_CHAR)
            {
                joinSequence = null;
                return false;
            }

            try
            {
                joinSequence = Parse(runningContext, startEntityName, text);
                return true;
            }
            catch
            {
                joinSequence = null;
                return false;
            }
        }

        /// <summary>
        /// 分析文本为关系序列
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="startEntityName"></param>
        /// <param name="text">为空则返回空序列</param>
        /// <returns></returns>
        public static JoinSequence Parse(IRunningContext runningContext, string startEntityName, string text)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(startEntityName), startEntityName);
            return new JoinSequence(runningContext.Service<IEntityService>().Configurator, startEntityName, InnerParseSegments(text));
        }

        /// <summary>
        /// 分析文本为关系序列
        /// </summary>
        /// <param name="entityConfigurator"></param>
        /// <param name="startEntityName"></param>
        /// <param name="text">为空则返回空序列</param>
        /// <returns></returns>
        public static JoinSequence Parse(EntityConfigurator entityConfigurator, string startEntityName, string text)
        {
            ArgumentValidation.CheckNull(nameof(entityConfigurator), entityConfigurator);
            ArgumentValidation.CheckEmpty(nameof(startEntityName), startEntityName);
            return new JoinSequence(entityConfigurator, startEntityName, InnerParseSegments(text));
        }

        /// <summary>
        /// 分析文本为未初始化的关系序列
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static JoinSequence InternalParseUninitialized(string text)
        {
            return new JoinSequence(null, null, InnerParseSegments(text));
        }

        /// <summary>
        /// 分析文本为未初始化的关系序列
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        internal static IEnumerable<JoinSegment> InnerParseSegments(string text)
        {
            List<JoinSegment> segments = new List<JoinSegment>();
            if (String.IsNullOrEmpty(text))
            {
                return segments;
            }

            char[] buffer = new char[text.Length];
            int bufferLength = 0;
            foreach (char chr in text)
            {
                switch (chr)
                {
                    case JoinSegment.POSITIVE_SYMBOL_CHAR:
                    case JoinSegment.NEGATIVE_SYMBOL_CHAR:
                        if (bufferLength > 0)
                        {
                            segments.Add(new JoinSegment(new string(buffer, 0, bufferLength)));
                            bufferLength = 0;
                        }
                        break;
                }
                buffer[bufferLength++] = chr;
            }

            if (bufferLength > 0)
            {
                char firstChar = buffer[0];
                if (firstChar != JoinSegment.POSITIVE_SYMBOL_CHAR && firstChar != JoinSegment.NEGATIVE_SYMBOL_CHAR)
                {
                    throw new EaException(String.Format("Invalid Join Sequence\"{0}\".", text));
                }
                segments.Add(new JoinSegment(new string(buffer, 0, bufferLength)));
            }

            return segments;
        }

        #endregion

        /// <summary>
        /// 追踪出关系对应的实体项
        /// </summary>
        /// <param name="entityConfigurator"></param>
        /// <param name="startEntityName"></param>
        /// <param name="joinPrefix"></param>
        /// <returns></returns>
        public static Entity GetEndEntity(EntityConfigurator entityConfigurator, string startEntityName, string joinPrefix)
        {
            ArgumentValidation.CheckNull(nameof(entityConfigurator), entityConfigurator);
            ArgumentValidation.CheckNull(nameof(startEntityName), startEntityName);

            if (String.IsNullOrEmpty(joinPrefix))
            {
                return entityConfigurator.Get(startEntityName);
            }

            JoinSequence sequence = Parse(entityConfigurator, startEntityName, joinPrefix);
            return sequence.EndEntity;
        }

        /// <summary>
        /// 追踪出关系对应的实体项
        /// </summary>
        /// <param name="configurator"></param>
        /// <param name="startEntityName"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public static EntityField Trace(EntityConfigurator configurator, string startEntityName, string joinPrefix, string fieldName)
        {
            ArgumentValidation.CheckNull(nameof(configurator), configurator);
            ArgumentValidation.CheckNull(nameof(startEntityName), startEntityName);
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);

            if (String.IsNullOrEmpty(joinPrefix))
            {
                return configurator.Get(startEntityName).Fields[fieldName];
            }

            JoinSequence sequence = Parse(configurator, startEntityName, joinPrefix);
            return sequence.EndEntity.Fields[fieldName];
        }

        /// <summary>
        /// 追踪出关系对应的实体项
        /// </summary>
        /// <param name="entityConfigurator"></param>
        /// <param name="startEntityName"></param>
        /// <param name="variableName"></param>
        /// <returns></returns>
        public static EntityField Trace(EntityConfigurator entityConfigurator, string startEntityName, string variableName)
        {
            ArgumentValidation.CheckNull(nameof(variableName), variableName);

            string sourcePrefix;
            string joinPrefix;
            string fieldName;
            VariableName.Split(variableName, out sourcePrefix, out joinPrefix, out fieldName);

            return Trace(entityConfigurator, startEntityName, joinPrefix, fieldName);
        }

        /// <summary>
        /// 分析变量，返回实体项
        /// </summary>
        /// <param name="entityConfigurator"></param>
        /// <param name="startEntityName"></param>
        /// <param name="variableName"></param>
        /// <returns></returns>
        public static EntityField GetModelItem(EntityConfigurator entityConfigurator, string startEntityName, string variableName)
        {
            string sourcePrefix;
            string joinPrefix;
            string fieldName;
            VariableName.Split(variableName, out sourcePrefix, out joinPrefix, out fieldName);

            if (String.IsNullOrEmpty(joinPrefix))
            {
                return entityConfigurator.Get(startEntityName).Fields[fieldName];
            }

            JoinSequence sequence = Parse(entityConfigurator, startEntityName, joinPrefix);
            return sequence.Last.GetField(fieldName);
        }

        #endregion

        #region 搜索符合条件的单片段关系序列或结对片段关系序列，返回所有结果

        /// <summary>
        /// 搜索所有候选关系片段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <param name="includeAdvanced">是否包含高级片段（如：结对关系、左连接）</param>
        /// <returns></returns>
        public static List<JoinSequence> FindCandidates(IRunningContext runningContext, string entityName, bool includeAdvanced)
        {
            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;

            List<JoinSequence> sequences = new List<JoinSequence>();
            HashSet<string> keys = new HashSet<string>();

            // 常用关系片段
            foreach(EntityJoin entityJoin in runningContext.Service<IEntityJoinsService>().Get(entityName).Items)
            {
                if (!keys.Contains(entityJoin.JoinSequence.ToString()))
                {
                    keys.Add(entityJoin.JoinSequence.ToString());
                    sequences.Add(entityJoin.JoinSequence);
                }
            }

            // 搜索出所有符合条件的关系片段，并转换为单片段关系序列
            foreach (JoinSegment segment in JoinSegment.FindCandidates(entityConfigurator, entityName, includeAdvanced))
            {
                if (!keys.Contains(segment.ToString()))
                {
                    keys.Add(segment.ToString());
                    sequences.Add(new JoinSequence(segment));
                }
            }

            // 搜索出所有符合条件的结对片段关系序列
            if (includeAdvanced)
            {
                Entity current = entityConfigurator.Get(entityName);
                foreach (EntityBicite currentBicite in current.Bicites)
                {
                    // 寻找反向关系
                    foreach (Entity entity in entityConfigurator.Entities)
                    {
                        foreach (EntityBicite bicite in entity.Bicites)
                        {
                            if (bicite == currentBicite || !bicite.HasSameTarget(currentBicite))
                            {
                                continue;
                            }

                            JoinSequence sequence = new JoinSequence(
                                new JoinSegment(false, currentBicite.Name, String.Empty, 0, null, null, currentBicite, null, currentBicite.Parent, null),
                                new JoinSegment(true, bicite.Name, String.Empty, 0, entity.Name, null, bicite, null, bicite.Parent, null));
                            if (!keys.Contains(sequence.ToString()))
                            {
                                keys.Add(sequence.ToString());
                                sequences.Add(sequence);
                            }
                        }
                    }
                }
            }

            return sequences;
        }

        #endregion

        #region IEnumerable<JoinSegment> 成员

        IEnumerator<JoinSegment> IEnumerable<JoinSegment>.GetEnumerator()
        {
            return segments.GetEnumerator();
        }

        #endregion

        #region IEnumerable 成员

        IEnumerator IEnumerable.GetEnumerator()
        {
            return segments.GetEnumerator();
        }

        #endregion

        #region 分析常用序列

        /// <summary>
        /// 分析单层正向序列
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static List<JoinSequence> GetPositives(IRunningContext runningContext, string entityName)
        {
            return GetPositives(runningContext.Service<IEntityService>().Configurator, entityName);
        }

        /// <summary>
        /// 分析单层正向序列
        /// </summary>
        /// <param name="entityConfigurator"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static List<JoinSequence> GetPositives(EntityConfigurator entityConfigurator, string entityName)
        {
            List<JoinSequence> results = new List<JoinSequence>();
            Entity entity = entityConfigurator.Get(entityName);

            foreach (EntitySicite sicite in entity.Sicites)
            {
                JoinSequence sequence = JoinSegment.Positive(sicite).ToSequence();
                results.Add(sequence);
            }

            foreach (EntityBicite bicite in entity.Bicites)
            {
                foreach (EntityBiciteItem biciteItem in bicite.Items)
                {
                    JoinSequence sequence = JoinSegment.Positive(biciteItem).ToSequence();
                    results.Add(sequence);
                }
            }

            foreach (EntityIntCite intCite in entity.IntCites)
            {
                JoinSequence sequence = JoinSegment.Positive(intCite).ToSequence();
                results.Add(sequence);
            }

            return results;
        }

        /// <summary>
        /// 分析单层负向序列
        /// </summary>
        /// <param name="entityConfigurator"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static List<JoinSequence> GetNegatives(IRunningContext runningContext, string entityName)
        {
            return GetNegatives(runningContext.Service<IEntityService>().Configurator, entityName);
        }

        /// <summary>
        /// 分析单层负向序列
        /// </summary>
        /// <param name="entityConfigurator"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static List<JoinSequence> GetNegatives(EntityConfigurator entityConfigurator, string entityName)
        {
            List<JoinSequence> results = new List<JoinSequence>();

            foreach (Entity negativeEntity in entityConfigurator.Entities)
            {
                foreach (EntitySicite sicite in negativeEntity.Sicites)
                {
                    if (sicite.TargetEntityName != entityName)
                    {
                        continue;
                    }
                    JoinSequence sequence = JoinSegment.Negative(sicite).ToSequence();
                    results.Add(sequence);
                }

                foreach (EntityBicite bicite in negativeEntity.Bicites)
                {
                    EntityBiciteItem biciteItem;
                    if (bicite.Items.TryGet(entityName, out biciteItem))
                    {
                        JoinSequence sequence = JoinSegment.Negative(biciteItem).ToSequence();
                        results.Add(sequence);
                    }
                }

                foreach (EntityIntCite intCite in negativeEntity.IntCites)
                {
                    if (intCite.TargetEntityName != entityName)
                    {
                        continue;
                    }
                    JoinSequence sequence = JoinSegment.Negative(intCite).ToSequence();
                    results.Add(sequence);
                }
            }

            return results;
        }

        /// <summary>
        /// 分析结对正负向序列
        /// </summary>
        /// <param name="entityConfigurator"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static List<JoinSequence> GetCouples(EntityConfigurator entityConfigurator, string entityName)
        {
            List<JoinSequence> results = new List<JoinSequence>();
            Entity entity = entityConfigurator.Get(entityName);

            foreach (EntityBicite firstBicite in entity.Bicites)
            {
                // 寻找匹配的反向二元关系
                foreach (Entity secondaryEntity in entityConfigurator.Entities)
                {
                    foreach (EntityBicite secondaryBicite in secondaryEntity.Bicites)
                    {
                        // 排除自身以及不匹配的反向二元关系
                        if (secondaryBicite == firstBicite || !firstBicite.HasSameTarget(secondaryBicite))
                        {
                            continue;
                        }

                        JoinSequence sequence = new JoinSequence(new JoinSegment(false, firstBicite.Name, string.Empty, 0, null, null, firstBicite, null, firstBicite.Parent, null),
                                                                 new JoinSegment(true, secondaryBicite.Name, string.Empty, 0, secondaryEntity.Name, null, secondaryBicite, null, secondaryBicite.Parent, null));
                        results.Add(sequence);
                    }
                }
            }

            return results;
        }

        #endregion

        #region 创建结对关系序列

        /// <summary>
        /// 创建结对关系序列
        /// </summary>
        /// <param name="positive"></param>
        /// <param name="negative"></param>
        /// <returns></returns>
        public static JoinSequence CreateTwins(EntityBicite positive, EntityBicite negative)
        {
            ArgumentValidation.CheckNull(nameof(positive), positive);
            ArgumentValidation.CheckNull(nameof(negative), negative);
            JoinSegment positiveSegment = new JoinSegment(false, positive.Name, String.Empty, 0, positive.Parent.Name, null, positive, null, positive.Parent, null);
            JoinSegment negativeSegment = new JoinSegment(true, negative.Name, String.Empty, 0, negative.Parent.Name, null, negative, null, negative.Parent, null);
            return new JoinSequence(positiveSegment, negativeSegment);
        }

        #endregion

        /// <summary>
        /// 创建结对关系序列
        /// </summary>
        /// <param name="positive"></param>
        /// <param name="negative"></param>
        /// <returns></returns>
        public static JoinSequence CreateTwins(EntityIdCite positive, EntityIdCite negative)
        {
            ArgumentValidation.CheckNull(nameof(positive), positive);
            ArgumentValidation.CheckNull(nameof(negative), negative);

            JoinSegment positiveSegment, negativeSegment;
            if (positive is EntityBicite positiveBicite)
            {
                if (negative is EntityBicite negativeBicite)
                {
                    positiveSegment = new JoinSegment(false, positive.Name, String.Empty, 0, positive.Parent.Name, null, positiveBicite, null, positive.Parent, null);
                    negativeSegment = new JoinSegment(true, negative.Name, String.Empty, 0, negative.Parent.Name, null, negativeBicite, null, negative.Parent, null);
                }
                else
                {
                    EntitySicite negativeSicite = (EntitySicite)negative;
                    positiveSegment = new JoinSegment(false, positive.Name, negativeSicite.TargetEntityName, negativeSicite.TargetEntity.Sn, positive.Parent.Name, null, positiveBicite, null, positive.Parent, null);
                    negativeSegment = new JoinSegment(true, negative.Name, null, 0, negative.Parent.Name, (EntitySicite)negative, null, null, negative.Parent, null);
                }
            }
            else
            {
                EntitySicite positiveSicite = (EntitySicite)positive;
                positiveSegment = new JoinSegment(false, positive.Name, null, 0, positive.Parent.Name, positiveSicite, null, null, positive.Parent, null);
                if (negative is EntityBicite negativeBicite)
                {
                    negativeSegment = new JoinSegment(true, negative.Name, positiveSicite.TargetEntityName, positiveSicite.TargetEntity.Sn, negative.Parent.Name, null, negativeBicite, null, negative.Parent, null);
                }
                else
                {
                    negativeSegment = new JoinSegment(true, negative.Name, null, 0, negative.Parent.Name, (EntitySicite)negative, null, null, negative.Parent, null);
                }
            }

            return new JoinSequence(positiveSegment, negativeSegment);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="first"></param>
        /// <param name="others"></param>
        /// <returns></returns>
        public static JoinSequence Create(JoinSegment first, params JoinSegment[] others)
        {
            ArgumentValidation.CheckNull(nameof(first), first);

            if (others.Length == 0)
            {
                return new JoinSequence(first);
            }

            List<JoinSegment> segments = new List<JoinSegment>(1 + others.Length);
            segments.Add(first);
            JoinSegment previous = first;
            foreach(JoinSegment segment in others)
            {
                // 检查匹配
                if (previous.EndEntity.Sn != segment.StartEntity.Sn)
                {
                    throw new ArgumentException("关系片段不匹配，无法组成关系序列。");
                }
                segments.Add(segment);
                previous = segment;
            }

            return new JoinSequence(segments.ToArray());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="first"></param>
        /// <param name="others"></param>
        /// <returns></returns>
        public static JoinSequence Create(JoinSequence first, params JoinSequence[] others)
        {
            ArgumentValidation.CheckNull(nameof(first), first);

            if (others.Length == 0)
            {
                return first;
            }

            List<JoinSegment> segments = new List<JoinSegment>(1 + others.Length);
            JoinSequence previous = first;
            if (!first.IsEmpty)
            {
                segments.AddRange(first.ToSegments());
            }

            foreach (JoinSequence sequence in others)
            {
                if (sequence.IsEmpty)
                {
                    continue;
                }

                // 检查匹配
                if (previous.EndEntity.Sn != sequence.StartEntity.Sn)
                {
                    throw new ArgumentException("关系片段不匹配，无法组成关系序列。");
                }
                segments.AddRange(sequence.ToSegments());
                previous = sequence;
            }

            if (segments.Count == 0)
            {
                return first;
            }
            else
            {
                return new JoinSequence(segments.ToArray());
            }
        }
    }
}
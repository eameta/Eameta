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

using Ea.Authorization;
using Ea.Authorization.Data;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authorization.Data
{
    /// <summary>
    /// 任一数据范围
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("39639203-620e-4df7-b28a-45d9069625fc")] //039263390e62f74db28a45d9069625fc
    public sealed class EitherDataRange: SecondaryMetaModelWithCombIdentified
    {
        IDataRangeParent parent;

        /// <summary>
        /// 
        /// </summary>
        public IDataRangeParent Parent
        {
            get { return parent; }
            internal set
            {
                parent = value;
                SetParentMetaModel(value);
            }
        }

        /// <summary>
        /// 先决条件：权限点
        /// </summary>
        public Comb PreconditionPurviewPointId
        {
            get;
            set;
        }

        /// <summary>
        /// 先决条件：权限点
        /// </summary>
        [XmlIgnore]
        public PurviewPoint PreconditionPurviewPoint
        {
            get;
            private set;
        }

        /// <summary>
        /// 先决条件
        /// </summary>
        public Expression Precondition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb DataRangeId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public DataRange DataRange
        {
            get;
            private set;
        }

        /// <summary>
        /// 数据筛选条件
        /// </summary>
        public Expression FilterCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <returns></returns>
        internal bool IsMatch(IRunningContext runningContext, Principal principal)
        {
            if (PreconditionPurviewPoint != null)
            {
                UserRight userRight = runningContext.Service<IRightService>().GetUserRight(runningContext, principal);
                if (!userRight.Check(PreconditionPurviewPoint.Id))
                {
                    return false;
                }
            }

            if (!Expression.IsNullOrEmpty(Precondition))
            {
                return Precondition.Evaluate<bool>(runningContext, ExpressionContext.Create(runningContext, ExpressionResource.Create(runningContext)));
            }

            // 无条件
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal Expression GetCondition()
        {
            Expression result = null;

            if (DataRange != null)
            {
                result = DataRange.GetCondition();
            }

            if (!Expression.IsNullOrEmpty(FilterCondition))
            {
                result = Expression.And(result, FilterCondition);
            }

            return result;
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            if (!PreconditionPurviewPointId.IsEmpty)
            {
                if (runningContext.Service<IPurviewPointService>().TryGet(PreconditionPurviewPointId, out var purviewPoint))
                {
                    PreconditionPurviewPoint = purviewPoint;
                }
            }

            if (!DataRangeId.IsEmpty)
            {
                if (runningContext.Service<IDataRangeService>().TryGet(DataRangeId, out var range))
                {
                    DataRange = range;
                }
            }
        }

        #endregion

        #region 模型方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            StringBuilder builder = new();

            if (PreconditionPurviewPoint != null)
            {
                builder.Append(PreconditionPurviewPoint.GetDesigningDisplayName(runningContext));
            }

            if (!Expression.IsNullOrEmpty(Precondition))
            {
                if (builder.Length > 0)
                {
                    builder.Append(" | ");
                }
                try
                {
                    builder.Append(Precondition.GetDisplayPlain(runningContext, ExpressionResource));
                }
                catch(Exception ex)
                {
                    builder.Append(ex.Message);
                }
            }

            if (!string.IsNullOrEmpty(ModelComment))
            {
                if (builder.Length > 0)
                {
                    builder.Append(" | ");
                }
                builder.Append(ModelComment);
            }

            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(IDataRangeParent.DataRanges), Id);
        }

        #endregion
    }
}

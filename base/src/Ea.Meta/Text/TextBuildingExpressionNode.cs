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
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Text
{
    /// <summary>
    /// 表达式节点
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("3efe7d03-0f02-47af-9696-fbd8c16abbd1")] //037dfe3e020faf479696fbd8c16abbd1
    public sealed class TextBuildingExpressionNode: TextBuildingNode
    {
        /// <summary>
        /// 
        /// </summary>
        public Expression Expression
        {
            get;
            set;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="builder"></param>
        protected override void DryRunItSelf(IRunningContext runningContext, StringBuilder builder)
        {
            ExpressionResource expressionResource = ExpressionResource;
            builder.Append(Expression?.GetDisplayPlain(runningContext, expressionResource));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            ExpressionResource expressionResource = ExpressionResource;
            return $"{Prefix}{Expression?.GetDisplayPlain(runningContext, expressionResource)}{Suffix}";
        }

        /// <summary>
        /// 收集表达式节点引用的来源字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceFieldBits"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        public override void CollectSourceFieldBits(IRunningContext runningContext, JoinFieldBits sourceFieldBits, ExpressionResource expressionResource, string sourcePrefix)
        {
            base.CollectSourceFieldBits(runningContext, sourceFieldBits, expressionResource, sourcePrefix);
            MergeExpressionSourceFieldBits(runningContext, sourceFieldBits, expressionResource, sourcePrefix, Expression);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override string EvaluateItSelf(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            object result = Expression.Evaluate<object>(runningContext, expressionContext);
            return runningContext.Kernel.Plain.Serialize(result);
        }
    }
}

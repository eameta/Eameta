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

namespace Ea.Json
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("9a4e7803-a481-4c41-8b16-bd3a98c5a9e9")] //03784e9a81a4414c8b16bd3a98c5a9e9
    public sealed class JsonBuildingValueNode : JsonBuildingNode
    {
        /// <summary>
        /// 
        /// </summary>
        public override sealed JsonBuildingNodeType NodeType => JsonBuildingNodeType.Value;

        /// <summary>
        /// 值
        /// </summary>
        public Expression ExpressionValue
        {
            get;
            set;
        }

        /// <summary>
        /// 收集值节点表达式引用的来源字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceFieldBits"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        public override void CollectSourceFieldBits(IRunningContext runningContext, JoinFieldBits sourceFieldBits, ExpressionResource expressionResource, string sourcePrefix)
        {
            base.CollectSourceFieldBits(runningContext, sourceFieldBits, expressionResource, sourcePrefix);
            MergeExpressionSourceFieldBits(runningContext, sourceFieldBits, expressionResource, sourcePrefix, ExpressionValue);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetNodeValueDisplayName()
        {
            return ExpressionValue?.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override object GetValue(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return ExpressionValue.Evaluate<object>(runningContext, expressionContext);
        }
    }
}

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

using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("a39c8303-40bd-42bf-ba9c-6aeba1fa11b1")] //03839ca3bd40bf42ba9c6aeba1fa11b1
    public sealed class BatchModifyItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string FieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Value
        {
            get;
            set;
        }

        /// <summary>
        /// 采用表达式
        /// </summary>
        public bool EnableExpression
        {
            get;
            set;
        }

        /// <summary>
        /// 表达式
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
        /// <param name="data"></param>
        public void Apply(IRunningContext runningContext, Edata data)
        {
            Entity entity = data.Entity;
            Type fieldType = entity.Fields[FieldName].DataType.NetType;
            if (EnableExpression)
            {
                ExpressionContext expressionContext = ExpressionContext.Create(runningContext, entity.ExpressionResource);
                expressionContext.VariableSources.Set(string.Empty, data);
                data[FieldName] = Expression.Evaluate(runningContext, expressionContext, fieldType);
            }
            else
            {
                data[FieldName] = runningContext.Kernel.Plain.Deserialize(fieldType, Value);
            }
        }
    }
}

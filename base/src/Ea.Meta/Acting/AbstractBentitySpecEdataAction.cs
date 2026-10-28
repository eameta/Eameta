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
using Ea.Data.Command;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Acting
{
    /// <summary>
    /// 限定表规格的数据活动基类
    /// </summary>
    public abstract class AbstractBentitySpecEdataAction<T>: AbstractEdataAction where T: BentitySpec
    {
        private T targetBentitySpec;

        /// <summary>
        /// 
        /// </summary>
        protected T TargetBentitySpec
        {
            get { return targetBentitySpec; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override Bentity TargetBentity
        {
            get { return TargetBentitySpec.Bentity; }
        }

        /// <summary>
        /// 数据标识表达式
        /// </summary>
        public Expression DataIdExpression
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        protected override void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            Edata data = GetData(runningContext, expressionContext);
            ProcessData(runningContext, expressionContext, data);
            SaveData(runningContext, expressionContext, data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected virtual Edata GetData(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            Comb dataId = DataIdExpression.Evaluate<Comb>(runningContext, expressionContext);
            return Inquiry.Get(runningContext, TargetBentity.EntityName, dataId);
        }

        /// <summary>
        /// 处理数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="data"></param>
        protected abstract void ProcessData(IRunningContext runningContext, ExpressionContext expressionContext, Edata data);

        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="data"></param>
        protected virtual void SaveData(IRunningContext runningContext, ExpressionContext expressionContext, Edata data)
        {
            runningContext.Transact($"执行“{GetDesigningDisplayName(runningContext)}({MetaUtil.BuildPath(this)})”的“{nameof(SaveData)}”方法。", trc =>
            {
                if (data.Status == DataStatus.Existing)
                {
                    EdataModifyCommand.Execute(runningContext, data);
                }
                else
                {
                    EdataAddCommand.Execute(runningContext, data);
                }
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeSelf(IRunningContext runningContext)
        {
            base.InitializeSelf(runningContext);
            if (!BentitySpec.TryGetValid(runningContext, out targetBentitySpec))
            {
                HasError = true;
            }
        }
    }
}

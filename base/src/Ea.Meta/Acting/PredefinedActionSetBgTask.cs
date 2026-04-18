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

using Ea.Background.Tasking;
using Ea.Data;
using Ea.Data.Filling;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Acting
{
    /// <summary>
    /// 后台执行的预定义动作集，用于异步执行，参考<see cref="Ea.Web.Data.Operational.AddOperationHyperlink"/>168行
    /// 默认重试一次，常规触发一次后，如果超过时间还没有执行状态，则再触发一次。如果有执行状态，则不触发。
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("9f7b8c03-3037-47cf-8ee1-08f0595d964a")] //038c7b9f3730cf478ee108f0595d964a
    public sealed class PredefinedActionSetBgTask : BgTask
    {
        /// <summary>
        /// 
        /// </summary>
        public PlainDictionary Sources
        {
            get;
            set;
        }

        /// <summary>
        /// 预定义动作集标识
        /// </summary>
        public Comb PredefinedActionSetId
        {
            get;
            set;
        }

        /// <summary>
        /// 采用事务
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool IsTransaction
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="taskItem"></param>
        protected override void DealWithItemImpl(IRunningContext runningContext, BgTaskItem taskItem)
        {
            PredefinedActionSet predefinedActionSet = runningContext.Service<IPredefinedActionSetService>().Get(PredefinedActionSetId);
            ExpressionContext expressionContext = new ExpressionContext(null, predefinedActionSet.ExpressionResource);
            AddSourcesTo(runningContext, expressionContext, Sources);
            if (IsTransaction)
            {
                runningContext.Transact($"异步执行{runningContext.GetString(typeof(PredefinedActionSet))}：{predefinedActionSet.GetDesigningDisplayName(runningContext)}。", trc =>
                {
                    predefinedActionSet.ActionSet.Execute(trc, expressionContext);
                });
            }
            else
            {
                predefinedActionSet.ActionSet.Execute(runningContext, expressionContext);
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="sources"></param>
        private static void AddSourcesTo(IRunningContext runningContext, ExpressionContext expressionContext, PlainDictionary sources)
        {
            ExpressionResource expressionResource = expressionContext.Resource;
            foreach (KeyValuePair<string, object> keyValue in sources)
            {
                if (expressionResource.Variables.TryGet(keyValue.Key, out DataItemResource dir))
                {
                    Entity entity = dir.GetSpec<Entity>();
                    Comb dataId = (Comb)keyValue.Value;
                    Edata data = Inquiry.Get(runningContext, entity.Name, dataId);
                    expressionContext.VariableSources.Set(dir.GlobalName, data);
                }
                else
                {
                    IParameter parameter = expressionResource.Parameters.Get(runningContext, keyValue.Key);
                    expressionContext.Parameters.Set(parameter.Name, keyValue.Value);
                }
            }
        }
    }
}

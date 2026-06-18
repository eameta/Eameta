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
    /// 预定义动作集
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("8d178803-987e-4cfc-b3e1-2088a1ff5b60")] //0388178d7e98fc4cb3e12088a1ff5b60
    public sealed class PredefinedActionSet: PredefinedBehavior
    {
        private ActionSet actionSet;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public override bool IsAsync
        {
            get => ActionSet.IsAsync;
            set => ActionSet.IsAsync = value;
        }

        /// <summary>
        /// 
        /// </summary>
        public ActionSet ActionSet
        {
            get { return actionSet ?? SetActionSet(new ActionSet()); }
            set
            {
                SetActionSet(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private ActionSet SetActionSet(ActionSet value)
        {
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(ActionSet);
            }
            return actionSet = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        protected override void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            ActionSet.Execute(runningContext, expressionContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override async Task ExecuteAsyncImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            await ActionSet.ExecuteAsync(runningContext, expressionContext);
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            ActionSet.Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void InitializeDescendants(HashSet<Comb> descendants)
        {
            ActionSet.Recurse(action =>
            {
                if (action is PredefinedBehaviorAction predefined)
                {
                    foreach (Comb descendant in predefined.PredefinedBehavior.EnsureDescendants())
                    {
                        descendants.Add(descendant);
                    }
                }
            });
        }

        #endregion
    }
}

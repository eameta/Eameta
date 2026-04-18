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
using System.Runtime.InteropServices;
using Ea.Acting;
using Ea.Api;
using Ea.Data;
using Ea.Data.Island;
using Ea.Expressive;
using Ea.Web.Data.Island;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 动作集按钮，提交时执行从上下文收集的动作序列
    /// </summary>
    [XmlSerializable]
    [Children]
    [GuidAttribute("b7558803-6205-4fb9-8753-285e708acf12")] //038855b70562b94f8753285e708acf12
    [HtmlTag(HtmlTag.Button)]
    [ControlTag(ControlTag.Application)]
    public sealed class ActionSetButton : HtmlButton
    {
        ActionSet actionSet;

        /// <summary>
        /// 动作集
        /// </summary>
        public ActionSet ActionSet
        {
            get
            {
                return actionSet ??= new ActionSet() { PropertyName = nameof(ActionSet), Parent = this };
            }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                    value.PropertyName = nameof(ActionSet);
                }
                actionSet = value;
            }
        }

        /// <summary>
        /// 启用事务
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool TransactionEnable
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 更新客户端数据岛
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool UpdateClientIsland
        {
            get;
            set;
        }

        /// <summary>
        /// 更新母窗口客户端数据岛
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool UpdateOpenerClientIsland
        {
            get;
            set;
        }

        /// <summary>
        /// 回发事件处理后调用
        /// </summary>
        /// <param name="eventArgument"></param>
        protected override sealed void OnPostBackEventRaised(string eventArgument)
        {
            ActionSet.EnsureInitialized(RunningContext);

            Collect();

            using (DataIslandBatcher batcher = DataIslandBatcher.OpenInherit(RunningContext, true))
            {
                ExpressionContext expressionContext = CreateExpressionContext();
                if (TransactionEnable)
                {
                    // 事务方式
                    Transact($"执行{GetString(GetType())}提交：{GetDesigningDisplayName(RunningContext)}。", trc => ActionSet.Execute(trc, expressionContext));
                }
                else
                {
                    ActionSet.Execute(RunningContext, expressionContext);
                }

                batcher.Commit();
            }

            // 获取数据岛的所有变化
            if (UpdateClientIsland)
            {
                IslandSyncResult result = new IslandSyncResult(RunningContext, (IDataIslandTransaction)RunningContext.GetDataIsland(), null, null);
                RunningContext.SaveDataIsland();

                if (UpdateOpenerClientIsland)
                {
                    Script.RegisterAfterJs(new JavascriptBuilder("Ea.getOpener().Ea.Island.updateByServer(").Append(JsonUtil.Serialize(Kernel, true, result)).Append(");"));
                }
                else
                {
                    Script.RegisterAfterJs(new JavascriptBuilder("Ea.Island.updateByServer(").Append(JsonUtil.Serialize(Kernel, true, result)).Append(");"));
                }
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            ActionSet.EnsureInitialized(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            SetContent(runningContext.GetString(GetType()));
        }
    }
}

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
using Ea.Data;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Operational;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Operational
{
    /// <summary>
    /// 新增操作自建按钮
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Add))]
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.Button)]
    [GuidAttribute("8f056d03-389e-4f8b-9d9a-0bef5815ad3d")] //036d058f9e388b4f9d9a0bef5815ad3d
    public sealed class AddOperationSelfButton : AddOperationButton
    {
        private string fillingTargetSourcePrefix;

        /// <summary>
        /// 
        /// </summary>
        public AddOperationSelfButton(): base(DataResourceCreatingType.Inherit)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        internal override string FillingTargetSourcePrefix
        {
            get
            {
                if (fillingTargetSourcePrefix == null)
                {
                    fillingTargetSourcePrefix = DataResource.Items.LocalGet<Edata>(String.Empty).GlobalName;
                }
                return fillingTargetSourcePrefix;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            Edata data = Bentity.CreateNew(RunningContext, true);
            current.Set(DataName, data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<Edata>(DataName, Operation.ToSpecs());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            // 新增数据的Id在回发后会变化，因此这里不进行验证
            Argument = null;
        }

        /// <summary>
        /// 不收集数据，提高执行效率
        /// </summary>
        protected override bool CollectEnable => false;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="actSequence"></param>
        protected override void AddAct(ActSequence actSequence)
        {
            // 预装填
            Filling.EnsureInitialized(RunningContext);
            ExpressionContext expressionContext = CreateExpressionContext();
            Filling.Fill(RunningContext, expressionContext);

            // 加入新增动作
            Edata data = DataContext.Get<Edata>(DataName);
            DataIsland.Set(data.DataKey, data.Diff());
            actSequence.Add(new AddOperationAct(Operation, data.Id), ActSequenceStage.Main);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            SetContent(runningContext.Service<IOperationService>().Get(OperationId).DisplayName.Get(runningContext));
        }
    }
}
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
using Ea.Data.Command;
using Ea.Data.Filling;
using Ea.Data.Island;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Operational
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Modify))]
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.Button)]
    [GuidAttribute("8f056d03-9fc0-4807-9786-66bfd0e54a40")] //036d058fc09f0748978666bfd0e54a40
    public class ModifyOperationButton : BentityOperationButton<ModifyOperation>
    {
        private ModifyOperationButtonFilling filling;
        private string fillingTargetSourcePrefix;

        /// <summary>
        /// 新增装填
        /// </summary>
        public ModifyOperationButtonFilling Filling
        {
            get { return filling ??= new() { Parent = this }; }
            set
            {
                filling = value;
                if (value != null)
                {
                    value.Parent = this;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        internal string FillingTargetSourcePrefix
        {
            get
            {
                if (fillingTargetSourcePrefix == null)
                {
                    fillingTargetSourcePrefix = DataResource.Items.Get<Edata>(DataName).GlobalName;
                }
                return fillingTargetSourcePrefix;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventArgument"></param>
        /// <param name="actSequence"></param>
        protected override void OnActSequenceExecuting(string eventArgument, ActSequence actSequence)
        {
            Edata data = DataContext.Get<Edata>(DataName);
            using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, true))
            {
                // 装填
                if (Filling != null && !Filling.IsEmpty)
                {
                    ExpressionContext expressionContext = CreateExpressionContext();
                    expressionContext.VariableSources.Set(Filling.TargetSourcePrefix, data);
                    Filling.Fill(RunningContext, expressionContext);
                }
                dataIslandBatcher.Modify(data.DataKey, data.Diff());
                dataIslandBatcher.Commit();
            }

            actSequence.Add(new ModifyOperationAct(Operation, data.Id), ActSequenceStage.Main);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            Filling?.EnsureInitialized(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            SetContent(new EnumText(UsualText.Save));
        }
    }
}
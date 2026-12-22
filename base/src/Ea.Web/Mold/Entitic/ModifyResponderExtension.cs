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
using Ea.Data;
using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Web.Properties;
using Ea.Web.Responsive;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [OperationResponderExtension(typeof(ModifyOperation))]
    [XmlSerializable]
    [GuidAttribute("3ed77403-e6cc-407c-9229-98afe3f8b545")] //0374d73ecce67c40922998afe3f8b545
    public sealed class ModifyResponderExtension : MutateOperationResponderExtension, IEdataLocalizer
    {
        /// <summary>
        /// 
        /// </summary>
        public ModifyResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <param name="modifyOperation"></param>
        /// <param name="responderId"></param>
        public ModifyResponderExtension(IRunningContext runningContext, Bentity bentity, ModifyOperation modifyOperation, Comb responderId)
            : base(runningContext.Kernel, typeof(Modify), bentity, modifyOperation, responderId)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public ModifyOperation ModifyOperation
        {
            get { return (ModifyOperation)BentityOperation; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override sealed bool EnableDataIsland
        {
            get => true;
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        bool IEdataLocalizer.Check(IRunningContext runningContext, Edata data, bool silence)
        {
            return ModifyOperation.CheckDataRange(runningContext, Principal.Current, data, silence);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataKey"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        void IEdataLocalizer.AddParametersTo(IRunningContext runningContext, DataKey dataKey, NameObjectCollection parameters)
        {
            parameters.Add(Modify.PARAM_ID, dataKey.Id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            if (BentityOperation.IsDefault(runningContext))
            {
                DisplayName.AddCandidate(new FormatMultilingualText(new ObjectMultilingualText(UsualTextTemplate.Modify0), Bentity.DisplayName));
            }
            else
            {
                DisplayName.AddCandidate(BentityOperation.DisplayName);
            }
        }
    }
}
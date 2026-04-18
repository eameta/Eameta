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
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Operational;
using Ea.Web.Responsive;
using Ea.Xml;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [OperationResponderExtension(typeof(GroupByOperation))]
    [XmlSerializable]
    [GuidAttribute("f49b7f03-6a16-4ff6-9a37-31c61699e5a9")] //037f9bf4166af64f9a3731c61699e5a9
    public sealed class GroupByResponderExtension : BentityOperationResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        public GroupByResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="operation"></param>
        /// <param name="responderId"></param>
        public GroupByResponderExtension(IRunningContext runningContext, GroupByOperation operation, Comb responderId)
            : base(runningContext.Kernel, typeof(GroupByPage), operation.Bentity.Entity, operation, responderId)
        {
            PageStyle = PageStyle.FluidHeight100R;
        }

        /// <summary>
        /// 
        /// </summary>
        public GroupByOperation GroupByOperation
        {
            get { return (GroupByOperation)BentityOperation; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            DisplayName.AddCandidate(GroupByOperation.GroupBy.DisplayName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="models"></param>
        protected override void InnerRegisterMetaModel(IRunningContext runningContext, ICollection<IMetaModel> models)
        {
            base.InnerRegisterMetaModel(runningContext, models);
            models.Add(GroupByOperation.GroupBy);
        }
    }
}

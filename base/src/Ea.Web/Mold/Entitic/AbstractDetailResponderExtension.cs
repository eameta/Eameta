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
using Ea.Web.Responsive;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractDetailResponderExtension : BentityOperationResponderExtension, IEdataLocalizer
    {
        /// <summary>
        /// 
        /// </summary>
        protected AbstractDetailResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="moldType"></param>
        /// <param name="bentity"></param>
        /// <param name="operation"></param>
        /// <param name="responderId"></param>
        public AbstractDetailResponderExtension(IRunningContext runningContext, Type moldType, Bentity bentity, BentityOperation operation, Comb responderId)
            : base(runningContext.Kernel, moldType, bentity.Entity, operation, responderId)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public QueryOperation QueryOperation
        {
            get { return (QueryOperation)BentityOperation; }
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
            return QueryOperation.CheckDataRange(runningContext, Principal.Current, data, silence);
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
            parameters.Add(Detail.PARAM_ID, dataKey.Id);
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
                DisplayName.AddCandidate(new FormatMultilingualText(new ObjectMultilingualText(UsualTextTemplate.Detail0), Bentity.DisplayName));
            }
            else
            {
                DisplayName.AddCandidate(BentityOperation.DisplayName);
            }
        }
    }
}
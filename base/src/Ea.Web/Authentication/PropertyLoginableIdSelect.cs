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
using Ea.Authentication;
using Ea.Authorization;
using Ea.Data;
using Ea.Web.UI;

namespace Ea.Web.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyUserKeySelect<TData>: AbstractPropertySelect<TData, Comb>
    {
        private bool optionsCreated;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyUserKeySelect(string propertyName) : base(propertyName)
        {
            LiveSearch = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool EnableGroup
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        protected override void OnBeforeGetCurrentValue()
        {
            base.OnBeforeGetCurrentValue();
            EnsureOptionsCreated();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            EnsureOptionsCreated();
        }

        /// <summary>
        /// 
        /// </summary>
        private void EnsureOptionsCreated()
        {
            if (optionsCreated)
            {
                return;
            }

            foreach (Edata data in RunningContext.Actuator<IDao>().CreateCriteria(Service<IBentitySpecService>().GetValid<LoginableBentitySpec>().EntityName).List())
            {
                Options.Add(new ControlDataItem<Comb>(data.GetToken(Kernel), data.Id));
            }

            optionsCreated = true;
        }
    }
}

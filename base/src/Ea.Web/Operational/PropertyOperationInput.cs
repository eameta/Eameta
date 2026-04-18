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

using Ea.Json;
using Ea.Operational;
using Ea.Web;
using Ea.Web.Iconic;
using Ea.Web.Responsive;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Operational
{
    /// <summary>
    /// 
    /// </summary>
    public class PropertyOperationInput<T>: AbstractPropertyDisplayValuePopupInput<T, Comb>
    {
        /// <summary>
        /// 
        /// </summary>
        public PropertyOperationInput(string propertyName)
        {
            PropertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        public OperationFilter Filter
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb FirstModuleId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override bool IsValueEmpty(Comb value)
        {
            return value == Comb.Empty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string GetDisplay(Comb value)
        {
            return Service<IOperationService>().Get(value).DisplayName.Get(RunningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string GetPopupUrl(Comb value)
        {
            return UrlBuilder.Create<OperationDisplayValuePopup>(Kernel)
                .AddIfNotNull(AbstractOperationDisplayValuePopup.PARAM_FILTER, Filter)
                .AddIf(!FirstModuleId.IsEmpty, OperationDisplayValuePopup.PARAM_MODULE, FirstModuleId)
                .AddIf(!value.IsEmpty, OperationDisplayValuePopup.PARAM_VALUE, value)
                .ToAbsoluteUrl(RunningContext, Request);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            base.CollectControl(prodromal);

            T data = DataContext.Get<T>(DataName);
            Eval.SetProperty(Kernel, data, PropertyName, GetPostBackValue());
        }
    }
}

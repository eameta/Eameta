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
using Ea.Expressive.MetaParameters;
using Ea.Extensive;
using Ea.Web.Data;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Expressive.MetaParameters
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(SiciteDataKeyMetaParameter))]
    [GuidAttribute("52737703-40b5-4510-b0ef-6f6d224d620c")] //03777352b5401045b0ef6f6d224d620c
    sealed class SiciteDataKeyParameterValueModify : AbstractMetaParameterValueModify<SiciteDataKeyMetaParameter>
    {
        private DataIdInput valueInput;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            SiciteDataKeyMetaParameter parameter = DataContext.Get<SiciteDataKeyMetaParameter>();
            MetaParameterValue parameterValue = DataContext.Get<MetaParameterValue>();
            DataKey dataKey = (DataKey)parameterValue.Value;

            String token = null;
            if (!dataKey.IsEmpty)
            {
                Inquiry.TryGetToken(RunningContext, dataKey, out token);
            }

            valueInput.EntityName = parameter.EntityName;
            valueInput.InitialDataId = dataKey.Id;
            valueInput.InitialValue = token;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateProperties(OneDimCellPanel cellPanel)
        {
            base.CreateProperties(cellPanel);

            cellPanel.CreateFormTitle(GetPropertyString<MetaParameterValue>(nameof(MetaParameterValue.Value)));
            cellPanel.CreateFormContent(valueInput = new DataIdInput());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameter"></param>
        /// <param name="parameterValue"></param>
        protected override void Collect(SiciteDataKeyMetaParameter parameter, MetaParameterValue parameterValue)
        {
            base.Collect(parameter, parameterValue);
            parameterValue.Value = new DataKey(GetEntity(parameter.EntityName).Sn, valueInput.GetPostBackDataId());
        }
    }
}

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
using Ea.Data;
using Ea.Data.Interactive;
using Ea.Json;
using Ea.Net;
using Ea.Web.Configuration;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(TextEnumBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Other))]
    [XmlSerializable]
    [GuidAttribute("3d0f9d03-aa94-4a31-8f3b-e6176306e08f")] //039d0f3d94aa314a8f3be6176306e08f
    public sealed class TextEnumBfieldSelect : AbstractBfieldSelect<string, TextEnumBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runtimeAccess"></param>
        protected override void PreRenderWhenReadWrite(BfieldRuntimeAccess runtimeAccess)
        {
            base.PreRenderWhenReadWrite(runtimeAccess);

            Edata data = GetEdata(DataContext);

            if (Bfield.MinLength <= 0)
            {
                AddOption(GetString(UsualText.EmptyBrackets), string.Empty);
            }
            foreach(string item in Bfield.GetItems(RunningContext))
            {
                AddOption(item, item);
            }
            InitialValue = data.GetString(Bfield.EntityFieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="value"></param>
        protected override void SetValue(Edata data, string value)
        {
            data[Bfield.EntityFieldName] = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        protected override void SetNonselectValue(Edata data)
        {
            if (Bfield.IsEmptiable)
            {
                Bfield.Empty(data);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);

            EnhancePluginEnable = false;
            SortEnable = false;
        }
    }
}

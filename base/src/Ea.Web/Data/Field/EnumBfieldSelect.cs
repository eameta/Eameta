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
using Ea.Data.Interactive;
using Ea.Json;
using Ea.Net;
using Ea.Web.Configuration;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Linq;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(EnumBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Other))]
    [XmlSerializable]
    [GuidAttribute("ea469303-f80b-44d0-ba03-f8cf15b222b0")] //039346ea0bf8d044ba03f8cf15b222b0
    public sealed class EnumBfieldSelect : AbstractBfieldSelect<Int32, EnumBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runtimeAccess"></param>
        protected override void PreRenderWhenReadWrite(BfieldRuntimeAccess runtimeAccess)
        {
            base.PreRenderWhenReadWrite(runtimeAccess);

            Multiple = Bfield.EnumType.IsFlagsEnum();
            Edata data = GetEdata(DataContext);

            foreach(object item in EnumUtil.GetValuesOrSingleValues(Bfield.EnumType))
            {
                AddOption(GetString(item), (int)item);
            }

            if (Multiple)
            {
                object enumValue = data.GetEnum(Bfield.EnumType, Bfield.EntityFieldName);
                List<object> objectItems = EnumUtil.Split(enumValue);
                List<int> intItems = new List<int>();
                foreach (object objectItem in objectItems)
                {
                    intItems.Add((int)objectItem);
                }
                InitialValues = intItems.ToArray();
            }
            else
            {
                InitialValue = data.GetInt32(Bfield.EntityFieldName);
            }

            Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".EnumBfieldSelect();"));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Edata data = GetEdata(DataContext);
            if (Bfield.EnumType.IsFlagsEnum())
            {
                // 位枚举
                if (TryGetPostBackValue(out int[] values))
                {
                    if (values.Length > 0)
                    {
                        int result = 0;
                        foreach (int value in values)
                        {
                            result += value;
                        }
                        SetValue(data, result);
                    }
                }
                else
                {
                    SetValue(data, 0);
                }
            }
            else
            {
                if (TryGetPostBackValue(out int value))
                {
                    SetValue(data, value);
                }
                else
                {
                    SetNonselectValue(data);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="value"></param>
        protected override void SetValue(Edata data, int value)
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

            EnhancePluginEnable = true;
            EnumBfield enumBfield = runningContext.Service<IBentityService>().Get(EntityName).Get<EnumBfield>(BfieldName);
            SortEnable = false;
        }
    }
}

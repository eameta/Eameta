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
using System.Linq;
using System.Runtime.InteropServices;
using Ea.Authentication;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Expressive.Normal;
using Ea.Data.Interactive;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Json;
using Ea.Web.Mold.Field;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;

namespace Ea.Web.Mold.Data
{
    /// <summary>
    /// 多选引用多表数据通用弹出多选（不可自定义）
    /// </summary>
    [Presence]
    [ResponderExtension(typeof(BiciteMultiplePickerPopupResponderExtension), Category = ResponderCategory.Bentity)]
    [XmlSerializable]
    [QueryString(MultiplePickerOptions.PARAM_TARGET_ENTITY, typeof(int[]), false)]
    [QueryString(MultiplePickerOptions.PARAM_HOST_ENTITY, typeof(int), false)]
    [QueryString(MultiplePickerOptions.PARAM_HOST_BFIELD, typeof(string), false)]
    [GuidAttribute("326eff60-fb53-4963-b9b1-78bd28b4a949")] //60ff6e3253fb6349b9b178bd28b4a949
    public sealed class BiciteMultiplePickerPopup : AbstractMultiplePickerPopup<BiciteMultiplePickerPopupResponderExtension>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Bentity[] targetBentities;

            string bfieldName;
            if (QueryString.TryGet(MultiplePickerOptions.PARAM_HOST_BFIELD, out bfieldName))
            {
                AbstractBiciteBfield bfield = GetBentity(QueryString.Get<int>(MultiplePickerOptions.PARAM_HOST_ENTITY)).Fields.Get<AbstractBiciteBfield>(bfieldName);
                targetBentities = bfield.GetCiteBentities(RunningContext);
            }
            else
            {
                int[] targetEntitySn = QueryString.GetArray<int>(MultiplePickerOptions.PARAM_TARGET_ENTITY);
                targetBentities = CUtil.Convert<int, Bentity>(targetEntitySn, i => GetBentity(i)).ToArray();
            }

            current.Set(new MultipleSingleTargets() { Bentities = targetBentities });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<MultipleSingleTargets>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            PageTitle = Formatter.String(Kernel, UsualTextTemplate.MultipleSelect0, String.Empty);

            MultiplePickerOptions pickerOptions = DataContext.Get<MultiplePickerOptions>();

            JavascriptBuilder jsBuilder = new JavascriptBuilder()
                .Append("window.").Append(pickerOptions.ClientSelector).Append(" = new Ea.Data.MultiBiciteBfieldSelector(")
                .String(pickerOptions.Picker)
                .CommaString(pickerOptions.Arg)
                .Append(");");
            Script.RegisterBeforeJs(jsBuilder.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        public static bool HasResponder(IRunningContext runningContext, string targetEntityName)
        {
            QueryOperation operation = BentityOperation.NullSafeGetDefault<QueryOperation>(runningContext, targetEntityName);
            return operation != null && operation.Bentity.Entity.HasIdField;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetEntityName"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        public static bool TryGetResponder(IRunningContext runningContext, string targetEntityName, out Responder responder)
        {
            if (HasResponder(runningContext, targetEntityName))
            {
                responder = Responder.Get<BiciteMultiplePickerPopup>(runningContext);
                return true;
            }

            responder = null;
            return false;
        }
    }
}

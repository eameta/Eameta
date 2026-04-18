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
using Ea.Authentication;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Inner;
using Ea.Json;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;

namespace Ea.Web.Mold.Data
{
    /// <summary>
    /// 多目标表通用弹出单选（不可自定义）
    /// </summary>
    [Presence]
    [ResponderExtension(typeof(MultipleSinglePickerPopupResponderExtension), Category = ResponderCategory.Bentity)]
    [XmlSerializable]
    [QueryString(SinglePickerOptions.PARAM_TARGET_ENTITY, typeof(int[]), false)]
    [QueryString(SinglePickerOptions.PARAM_HOST_ENTITY, typeof(int), false)]
    [QueryString(SinglePickerOptions.PARAM_HOST_BFIELD, typeof(string), false)]
    [GuidAttribute("a2c37803-323a-42ca-85b5-5ca13909b337")] //0378c3a23a32ca4285b55ca13909b337
    public sealed class MultipleSinglePickerPopup : AbstractMultipleSinglePickerPopup<MultipleSinglePickerPopupResponderExtension>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Bentity[] targeBentities;

            string bfieldName;
            if (QueryString.TryGet(SinglePickerOptions.PARAM_HOST_BFIELD, out bfieldName))
            {
                AbstractBiciteBfield bfield = GetBentity(QueryString.Get<int>(SinglePickerOptions.PARAM_HOST_ENTITY)).Fields.Get<AbstractBiciteBfield>(bfieldName);
                targeBentities = bfield.GetCiteBentities(RunningContext);
            }
            else
            {
                int[] targetEntitySn = QueryString.GetArray<int>(SinglePickerOptions.PARAM_TARGET_ENTITY);
                targeBentities = CUtil.Convert<int, Bentity>(targetEntitySn, i => GetBentity(i)).ToArray();
            }

            current.Set(new MultipleSingleTargets() { Bentities = targeBentities });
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

            PageTitle = Formatter.String(Kernel, UsualTextTemplate.SingleSelect0, String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public static bool HasResponder(IRunningContext runningContext, AbstractBiciteBfield bfield)
        {
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <param name="responder"></param>
        /// <returns></returns>
        public static bool TryGetResponder(IRunningContext runningContext, AbstractBiciteBfield bfield, out Responder responder)
        {
            responder = Responder.Get<MultipleSinglePickerPopup>(runningContext);
            return true;
        }

    }
}

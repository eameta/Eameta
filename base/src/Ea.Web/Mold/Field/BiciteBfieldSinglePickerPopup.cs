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
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Inner;
using Ea.Json;
using Ea.Web.Mold.Entitic;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    [Presence]
    [MultipleResponder(ProcessorType = typeof(BiciteBfieldSinglePickerPopupResponderProcessor))]
    [XmlSerializable]
    [ResponderExtension(typeof(BiciteBfieldSinglePickerPopupResponderExtension), Category = ResponderCategory.Bentity)]
    [GuidAttribute("cdd57403-b8dc-4f02-9051-a5827c906ee6")] //0374d5cddcb8024f9051a5827c906ee6
    public sealed class BiciteBfieldSinglePickerPopup : AbstractMultipleSinglePickerPopup<BiciteBfieldSinglePickerPopupResponderExtension>
    {
        internal const string LOCATIONS_CACHE_KEY = "Locations";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public static bool HasResponder(IRunningContext runningContext, AbstractBiciteBfield bfield)
        {
            ResponderMold mold = ResponderMold.GetManager(runningContext.Kernel).Get(typeof(BiciteBfieldSinglePickerPopup));
            IDictionary<string, IDictionary<string, List<Responder>>> locations = mold.GetItems<IDictionary<string, IDictionary<string, List<Responder>>>>(runningContext, LOCATIONS_CACHE_KEY);
            List<Responder> list;
            if (CUtil.TryGet<string, string, List<Responder>>(locations, bfield.Parent.EntityName, bfield.Name, out list))
            {
                return list.Count > 0;
            }
            return false;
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
            ResponderMold mold = ResponderMold.GetManager(runningContext.Kernel).Get(typeof(BiciteBfieldSinglePickerPopup));
            IDictionary<string, IDictionary<string, List<Responder>>> locations = mold.GetItems<IDictionary<string, IDictionary<string, List<Responder>>>>(runningContext, LOCATIONS_CACHE_KEY);
            List<Responder> list;
            if (CUtil.TryGet<string, string, List<Responder>>(locations, bfield.Parent.EntityName, bfield.Name, out list))
            {
                responder = CUtil.First(list, false);
                return responder != null;
            }

            responder = null;
            return false;
        }
    }
}

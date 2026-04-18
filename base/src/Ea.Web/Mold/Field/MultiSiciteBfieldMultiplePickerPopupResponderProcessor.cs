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

using Ea.Web.Responsive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MultiSiciteBfieldMultiplePickerPopupResponderProcessor : IMultipleResponderProcessor
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="items"></param>
        /// <param name="responders"></param>
        public void Process(IRunningContext runningContext, Dictionary<string, object> items, ICollection<Responder> responders)
        {
            IDictionary<string, IDictionary<string, List<Responder>>> locations = new Dictionary<string, IDictionary<string, List<Responder>>>();
            foreach(Responder responder in responders)
            {
                MultiSiciteBfieldMultiplePickerPopupResponderExtension extension = (MultiSiciteBfieldMultiplePickerPopupResponderExtension)responder.GetExtension(runningContext);
                List<Responder> list = CUtil.EnsureGet<string, string, List<Responder>>(locations, extension.Bfield.Parent.EntityName, extension.BfieldName);
                list.Add(responder);
            }
            items.Add(MultiSiciteBfieldMultiplePickerPopup.LOCATIONS_CACHE_KEY, locations);
        }
    }
}

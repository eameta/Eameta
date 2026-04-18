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
using Ea.Web.Responsive;
using Ea.Web.UI;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    [QueryString(SinglePickerOptions.PARAM_PICKER, typeof(string), true)]
    [QueryString(SinglePickerOptions.PARAM_ARG, typeof(string), false)]
    [QueryString(SinglePickerOptions.PARAM_HOST_DATA_ID, typeof(Comb), false)]
    [QueryString(SinglePickerOptions.PARAM_INITIAL_TARGET, typeof(int), false)]
    public abstract class AbstractMultiplePickerPopup<T> : AbstractDesignablePageControl<T> where T: ResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            MultiplePickerOptions pickerOptions = new MultiplePickerOptions(QueryString.Get<string>(MultiplePickerOptions.PARAM_PICKER), QueryString.Get<string>(MultiplePickerOptions.PARAM_ARG, null), this);
            int initialTargetEntitySn;
            if (QueryString.TryGet(MultiplePickerOptions.PARAM_INITIAL_TARGET, out initialTargetEntitySn))
            {
                pickerOptions.InitialTargetEntitySn = initialTargetEntitySn;
            }
            current.Set(pickerOptions);
            current.Set(new CheckBoxListOptions(pickerOptions.CheckBoxName, new HashSet<string>()));
            current.Set(new BatchChoice(pickerOptions.CheckBoxName, null, null, true));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<MultiplePickerOptions>().Add<CheckBoxListOptions>().Add<BatchChoice>();
        }
    }
}

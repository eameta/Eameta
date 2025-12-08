using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Web.Responsive;
using Ea.Web.UI;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 
    /// </summary>
    [QueryString(SinglePickerOptions.PARAM_PICKER, typeof(string), true)]
    [QueryString(SinglePickerOptions.PARAM_ARG, typeof(string), false)]
    [QueryString(SinglePickerOptions.PARAM_HOST_DATA_ID, typeof(Comb), false)]
    [QueryString(SinglePickerOptions.PARAM_INITIAL_TARGET, typeof(int), false)]
    public abstract class AbstractMultipleSinglePickerPopup<T> : AbstractDesignablePageControl<T> where T: ResponderExtension
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            SinglePickerOptions singleSelectOptions = new SinglePickerOptions(QueryString.Get<string>(SinglePickerOptions.PARAM_PICKER), QueryString.Get<string>(SinglePickerOptions.PARAM_ARG, null), this);
            int initialTargetEntitySn;
            if (QueryString.TryGet(SinglePickerOptions.PARAM_INITIAL_TARGET, out initialTargetEntitySn))
            {
                singleSelectOptions.InitialTargetEntitySn = initialTargetEntitySn;
            }
            current.Set(singleSelectOptions);
            current.Set(new RadioListOptions(singleSelectOptions.RadioName, null));
            current.Set(new BatchChoice(singleSelectOptions.RadioName, null, null, false));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<SinglePickerOptions>().Add<RadioListOptions>().Add<BatchChoice>();
        }
    }
}

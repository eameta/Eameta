using Ea.Data;
using Ea.ValueRanging;
using Ea.Web;
using Ea.Web.Iconic;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    public class BentityInput: AbstractValueDisplayPopupInput<string>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="button"></param>
        protected override void SetIcon(HtmlClientButton button)
        {
            button.SetIcon(new EnumIconKey(Bicons.DocumentSpreadsheet));
        }

        /// <summary>
        /// 获取器，实现<see cref="IBentityValueRangeBentityGetter"/>
        /// </summary>
        public Type BentityGetterType
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string GetInitialValue()
        {
            return InitialValue;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override bool IsValueEmpty(string value)
        {
            return string.IsNullOrEmpty(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string GetDisplay(string value)
        {
            return Service<IBentityService>().Get(value).DisplayName.Get(RunningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string GetPopupUrl(string value)
        {
            Comb moduleId = Comb.Empty;
            if (!string.IsNullOrEmpty(value))
            {
                moduleId = GetBentity(value).ModuleId;
            }
            return UrlBuilder.Create<BentityValueRangeBentityPickup>(Kernel)
                .Add(BentityValueRangeBentityPickup.PARAM_GETTER, BentityGetterType ?? typeof(BentityGetter.All))
                .AddIf(!moduleId.IsEmpty, BentityValueRangeBentityPickup.PARAM_MODULE, moduleId)
                .AddIf(!string.IsNullOrEmpty(value), BentityValueRangeBentityPickup.PARAM_VALUE, value)
                .ToAbsoluteUrl(RunningContext, Request);
        }
    }
}

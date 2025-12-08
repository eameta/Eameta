using Ea.Web.Responsive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    sealed class BentitySinglePickerPopupResponderProcessor : IMultipleResponderProcessor
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="items"></param>
        /// <param name="responders"></param>
        public void Process(IRunningContext runningContext, Dictionary<string, object> items, ICollection<Responder> responders)
        {
            IDictionary<string, List<Responder>> locations = new Dictionary<string, List<Responder>>();
            foreach(Responder responder in responders)
            {
                BentitySinglePickerPopupResponderExtension extension = (BentitySinglePickerPopupResponderExtension)responder.GetExtension(runningContext);
                List<Responder> list = CUtil.EnsureGet<string, List<Responder>>(locations, extension.EntityName);
                list.Add(responder);
            }
            items.Add(BentitySinglePickerPopup.LOCATIONS_CACHE_KEY, locations);
        }
    }
}

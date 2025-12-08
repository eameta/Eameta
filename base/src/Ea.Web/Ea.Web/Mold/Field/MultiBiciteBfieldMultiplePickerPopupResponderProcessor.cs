using Ea.Web.Responsive;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MultiBiciteBfieldMultiplePickerPopupResponderProcessor : IMultipleResponderProcessor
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
                MultiBiciteBfieldMultiplePickerPopupResponderExtension extension = (MultiBiciteBfieldMultiplePickerPopupResponderExtension)responder.GetExtension(runningContext);
                List<Responder> list = CUtil.EnsureGet<string, string, List<Responder>>(locations, extension.Bfield.Parent.EntityName, extension.BfieldName);
                list.Add(responder);
            }
            items.Add(MultiBiciteBfieldMultiplePickerPopup.LOCATIONS_CACHE_KEY, locations);
        }
    }
}

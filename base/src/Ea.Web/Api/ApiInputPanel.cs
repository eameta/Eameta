using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Ea.Xml;
using Ea.Json;

namespace Ea.Web.Api
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ApiInputPanel: AbstractApiInputOutputPanel
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override JsonDictionary GetJson()
        {
            JsonDictionary json = null;

            Type ioType = DataContext.Get<ResponderMold>().ApiInputType;
            if (ioType != null)
            {
                object instance = XmlUtil.CreateSample(Kernel, ioType);
                json = new JsonSerializer(XmlClass.GetPool(Kernel), false) { EnableComment = true }.Serialize(Kernel, instance);
            }

            if (json == null)
            {
                Type ioJsonGetterType = DataContext.Get<ResponderMold>().ApiInputJsonGetterType;
                if (ioJsonGetterType != null)
                {
                    json = (JsonDictionary)Kernel.CreateInstance<IKernelGetter>(ioJsonGetterType).Get(Kernel);
                }
            }

            return json;
        }
    }
}

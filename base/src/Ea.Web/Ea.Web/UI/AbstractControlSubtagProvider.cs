using System;
using System.Collections.Generic;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractControlSubtagProvider<T> : IControlSubtagProvider where T : System.Enum
    {
        /// <summary>
        /// 
        /// </summary>
        public abstract ControlTag Tag
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public ICollection<ControlSubtag> Get(Kernel kernel)
        {
            List<ControlSubtag> tags = new();
            foreach (T tag in Enum.GetValues(typeof(T)))
            {
                tags.Add(new ControlSubtag(Tag, tag.ToString(), kernel.Resource.GetString(tag)));
            }
            return tags;
        }
    }
}

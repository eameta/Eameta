using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Json
{
    /// <summary>
    /// 
    /// </summary>
    public class JsonDeserializingTypeDetectorAttribute: Attribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeDetector"></param>
        public JsonDeserializingTypeDetectorAttribute(Type typeDetector)
        {
            TypeDetector = typeDetector;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type TypeDetector
        {
            get;
        }
    }
}

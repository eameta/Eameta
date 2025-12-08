using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Filling;
using Ea.Xml;

namespace Ea.Data.Interactive
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    public abstract class AbstractBentityIntercomputation : AbstractIntercomputation
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH = @"Data\Intercomputation\Bentity";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH, EntityName, Plain.Serialize(Id));
        }
    }
}

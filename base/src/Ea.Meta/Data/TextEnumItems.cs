using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 文本枚举项集
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("abd29b03-2026-4faf-9d2f-b35e94307543")] //039bd2ab2620af4f9d2fb35e94307543
    public sealed class TextEnumItems: PrimaryMetaModelWithCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = @$"Data\{nameof(TextEnumItems)}";

        /// <summary>
        /// 项集
        /// </summary>
        public string[] Items
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, Id.ToString());
        }
    }
}

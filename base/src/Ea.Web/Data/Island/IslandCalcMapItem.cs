using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("f2078b03-d514-44f3-b293-edba223c3302")] //038b07f214d5f344b293edba223c3302
    public sealed class IslandCalcMapItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string SourcePrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Alias
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataKey DataKey
        {
            get;
            set;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Json;
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("ffd67403-8b96-4b66-bcc2-cb4b39523994")] //0374d6ff968b664bbcc2cb4b39523994
    public sealed class IslandEdataModify
    {
        private JsonDictionary changes;

        /// <summary>
        /// 
        /// </summary>
        public IslandEdataModify()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        internal IslandEdataModify(DataIslandData data)
        {
#if DEBUG
            Debug.AssertIsNotNull(data);
#endif
            EntitySn = data.Sn;
            DataId = data.Id;
            Changes = data.ToJson(false);
        }

        /// <summary>
        /// 
        /// </summary>
        public int EntitySn
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb DataId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public JsonDictionary Changes
        {
            get { return changes ?? (changes = new JsonDictionary()); }
            set { changes = value; }
        }
    }
}

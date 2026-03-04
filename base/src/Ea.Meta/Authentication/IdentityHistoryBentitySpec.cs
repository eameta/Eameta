using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Field;
using Ea.Xml;

namespace Ea.Authentication
{
    /// <summary>
    /// 会话历史表规格
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("0e467e03-493a-471f-b697-0a8c56d1717a")] //037e460e3a491f47b6970a8c56d1717a
    public sealed class IdentityHistoryBentitySpec : AbstractIdentityBentitySpec
    {
        /// <summary>
        /// 
        /// </summary>
        public string ReasonBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(100)]
        public TextBfield ReasonBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string LogoutAtBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [DateTimeBfieldDescription(DateTimePrecise.Second)]
        public DateTimeBfield LogoutAtBfield
        {
            get;
            private set;
        }
    }
}

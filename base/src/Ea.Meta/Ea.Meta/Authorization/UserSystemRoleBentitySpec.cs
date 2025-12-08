using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Field;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [BentitySpec]
    [XmlSerializable]
    [GuidAttribute("43a69103-d189-4928-904d-3d5f18a8305f")] //0391a64389d12849904d3d5f18a8305f
    public sealed class UserSystemRoleBentitySpec : BentitySpec
    {
        /// <summary>
        /// 
        /// </summary>
        public string UserBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [BiciteBfieldDescription(UserEntityTag.NAME, DeletingMode = CiteDeletingMode.Cascading)]
        public BiciteBfield UserBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SystemRoleBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [SiciteBfieldDescription(typeof(SystemRoleBentitySpec), IsEmptiable = false)]
        public SiciteBfield SystemRoleBfield
        {
            get;
            private set;
        }
    }
}


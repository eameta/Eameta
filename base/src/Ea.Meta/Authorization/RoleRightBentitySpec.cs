using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Field;
using Ea.Data.Primitive;
using Ea.Globalization;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [MetaModelRequires(typeof(Bentity), typeof(Entity))]
    [XmlSerializable]
    [GuidAttribute("e0576d03-3e8f-47b5-b18a-d4c1e8c634ee")] //036d57e08f3eb547b18ad4c1e8c634ee
    public sealed class RoleRightBentitySpec : BentitySpec
    {
        private string roleBfieldName;
        private string contentBfieldName;

        private BiciteBfield roleBfield;
        private LongTextBfield contentBfield;

        /// <summary>
        /// 权限角色字段
        /// </summary>
        public string RoleBfieldName
        {
            get { return roleBfieldName; }
            set { roleBfieldName = value; }
        }

        /// <summary>
        /// 权限角色字段
        /// </summary>
        [XmlIgnore]
        [BiciteBfieldDescription(RoleEntityTag.NAME, DeletingMode = CiteDeletingMode.Cascading)]
        public BiciteBfield RoleBfield
        {
            get { return roleBfield; }
            private set { roleBfield = value; }
        }

        /// <summary>
        /// 权限内容字段
        /// </summary>
        public string ContentBfieldName
        {
            get { return contentBfieldName; }
            set { contentBfieldName = value; }
        }

        /// <summary>
        /// 权限内容字段
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(9999999)]
        public LongTextBfield ContentBfield
        {
            get { return contentBfield; }
            private set { contentBfield = value; }
        }
    }
}


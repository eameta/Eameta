using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Field;
using Ea.Data.Spec;
using Ea.Globalization;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [BentityDescription(EntityTags = new string[] {RoleEntityTag.NAME}, TokenBfield = nameof(NameBfieldName))]
    [XmlSerializable]
    [GuidAttribute("d3d67403-067b-4613-af58-befadc1a7047")] //0374d6d37b061346af58befadc1a7047
    public sealed class SystemRoleBentitySpec: BentitySpec
    {
        /// <summary>
        /// 内置角色名称表
        /// </summary>
        public string EnumBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 内置角色名称表
        /// </summary>
        [EnumBfieldDescription(typeof(SystemRoles))]
        public EnumBfield EnumBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 内置角色表序号字段
        /// </summary>
        public string EntitySnBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 内置角色表序号字段
        /// </summary>
        public EntitySnBfield EntitySnBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 名称字段
        /// </summary>
        public string NameBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 名称字段
        /// </summary>
        [TextBfieldDescription(30)]
        public TextBfield NameBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 可授权字段
        /// </summary>
        public string AuthorizableBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 可授权字段
        /// </summary>
        public BooleanBfield AuthorizableBfield
        {
            get;
            private set;
        }
    }
}


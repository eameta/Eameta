using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Field;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 角色继承规格
    /// </summary>
    [BentitySpec(WithoutIdentifier = true)]
    [XmlSerializable]
    [GuidAttribute("f2576d03-46be-4947-ad31-f8e5eb55ac52")] //036d57f2be464749ad31f8e5eb55ac52
    public sealed class RoleInheritBentitySpec : BentitySpec
    {
        private RoleInheritItemCollection items;

        /// <summary>
        /// 传递关系存储表起始字段
        /// </summary>
        public string FromBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 传递关系存储表起始字段
        /// </summary>
        [BiciteBfieldDescription(RoleEntityTag.NAME, DeletingMode = CiteDeletingMode.Cascading)]
        public BiciteBfield FromBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 传递关系存储表目标字段
        /// </summary>
        public string ToBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 传递关系存储表目标字段
        /// </summary>
        [BiciteBfieldDescription(RoleEntityTag.NAME, DeletingMode = CiteDeletingMode.Cascading)]
        public BiciteBfield ToBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 传递关系集合
        /// </summary>
        public RoleInheritItemCollection Items
        {
            get { return items ??= new RoleInheritItemCollection(); }
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (!IsValid())
            {
                return;
            }

            foreach (RoleInheritItem item in Items)
            {
                item.Initialize(runningContext);
            }
        }

        #endregion
    }
}


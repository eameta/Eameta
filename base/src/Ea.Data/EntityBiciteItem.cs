using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("8dd77403-a1c8-4bb8-aaed-d41597bdec62")] //0374d78dc8a1b84baaedd41597bdec62
    public sealed class EntityBiciteItem
    {
        private EntityBicite parent;
        private string targetEntityName;

        private bool fromTag;
        private Entity targetEntity;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public EntityBicite Parent
        {
            get { return parent; }
            internal set { parent = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string TargetEntityName
        {
            get { return targetEntityName; }
            set { targetEntityName = value; }
        }

        /// <summary>
        /// 来自标签（用于XML序列化时动态忽略判断）
        /// </summary>
        [XmlIgnore]
        public bool FromTag
        {
            get { return fromTag; }
            internal set { fromTag = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Entity TargetEntity
        {
            get { return targetEntity; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityConfigurator"></param>
        internal void Initialize(EntityConfigurator entityConfigurator)
        {
            targetEntity = entityConfigurator.Get(TargetEntityName);
        }
    }
}

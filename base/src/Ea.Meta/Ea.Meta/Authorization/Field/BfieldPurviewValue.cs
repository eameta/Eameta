using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Authorization.Field
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c8d57403-ecf5-432e-9f50-1b1b577708c1")] //0374d5c8f5ec2e439f501b1b577708c1
    public sealed class BfieldPurviewValue
    {
        private string name;
        private BfieldPurviewTypes types;

        /// <summary>
        /// 
        /// </summary>
        public BfieldPurviewValue()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public BfieldPurviewValue(string name)
        {
            Name = name;
        }

        /// <summary>
        /// 字段名
        /// </summary>
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        /// <summary>
        /// 权限类型
        /// </summary>
        public BfieldPurviewTypes Types
        {
            get { return types; }
            set { types = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool IsAnyTrue()
        {
            return Types > 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool IsAllTrue()
        {
            return Types == BfieldPurviewTypes.All;
        }
    }
}

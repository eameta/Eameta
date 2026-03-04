using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Authorization.Field
{
    /// <summary>
    /// 表单权限值
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c1d57403-0b9b-45c3-b7ae-02883c97baf7")] //0374d5c19b0bc345b7ae02883c97baf7
    public sealed class BentityPurviewValue
    {
        private string entityName;
        private BfieldPurviewValueCollection fields;

        /// <summary>
        /// 
        /// </summary>
        public BentityPurviewValue()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        public BentityPurviewValue(string entityName)
        {
            EntityName = entityName;
        }

        /// <summary>
        /// 表名
        /// </summary>
        public string EntityName
        {
            get { return entityName; }
            set { entityName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public BfieldPurviewValueCollection Fields
        {
            get { return fields ?? (fields = new BfieldPurviewValueCollection(this)); }
        }
    }
}

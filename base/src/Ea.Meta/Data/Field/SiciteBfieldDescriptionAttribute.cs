using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.Field
{
    /// <summary>
    /// 引用单表字段描述特征基类
    /// </summary>
    public class SiciteBfieldDescriptionAttribute : BfieldDescriptionAttribute
    {
        private readonly string entityName;
        private readonly Type entitySpecType;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        public SiciteBfieldDescriptionAttribute(string entityName)
        {
            this.entityName = entityName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entitySpecType"></param>
        public SiciteBfieldDescriptionAttribute(Type entitySpecType)
        {
            this.entitySpecType = entitySpecType;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get { return entityName; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Type EntitySpecType
        {
            get { return entitySpecType; }
        }

        /// <summary>
        /// 
        /// </summary>
        public CiteDeletingMode DeletingMode
        {
            get;
            set;
        } = CiteDeletingMode.Auto;

        /// <summary>
        /// 跳过引用检查
        /// </summary>
        public bool SkipCitingCheck
        {
            get;
            set;
        }
    }
}

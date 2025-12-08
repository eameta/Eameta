using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.Field
{
    /// <summary>
    /// 引用多表字段描述特征基类
    /// </summary>
    public class BiciteBfieldDescriptionAttribute : BfieldDescriptionAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityTag"></param>
        public BiciteBfieldDescriptionAttribute(string entityTag)
        {
            EntityTag = entityTag;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityTag
        {
            get;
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

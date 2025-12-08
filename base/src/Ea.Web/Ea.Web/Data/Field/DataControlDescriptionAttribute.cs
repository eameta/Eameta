using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 数据控件描述
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public sealed class DataControlDescriptionAttribute: Attribute
    {
        private readonly DataControlTargets targets;
        private readonly Type bfieldType;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targets"></param>
        /// <param name="bfieldType"></param>
        public DataControlDescriptionAttribute(DataControlTargets targets, Type bfieldType)
        {
            this.targets = targets;
            this.bfieldType = bfieldType;
        }

        /// <summary>
        /// 目标
        /// </summary>
        public DataControlTargets Targets
        {
            get { return targets; }
        }

        /// <summary>
        /// 业务元素类型
        /// </summary>
        public Type BfieldType
        {
            get { return bfieldType; }
        }

        /// <summary>
        /// 是否是缺省控件
        /// </summary>
        public bool IsDefault
        {
            get;
            set;
        }

        /// <summary>
        /// 匹配器类型，匹配器应实现接口<see cref="IDataControlFilter"/>
        /// </summary>
        public Type FilterType
        {
            get;
            set;
        }
    }
}

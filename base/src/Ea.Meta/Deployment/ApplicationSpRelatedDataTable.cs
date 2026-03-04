using Ea.Data;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Deployment
{
    /// <summary>
    /// 应用包规格初始数据表的连带表
    /// </summary>
    public sealed class ApplicationSpRelatedDataTable
    {
        /// <summary>
        /// 
        /// </summary>
        public Bentity Bentity
        {
            get;
            set;
        }

        /// <summary>
        /// 排除字段名
        /// </summary>
        public string[] ExcludeBfieldNames
        {
            get;
            set;
        }

        /// <summary>
        /// 关联来源字段（即因为该字段关联当前表，导致当前表成为连带表）
        /// </summary>
        public AbstractCiteBfield ByBfield
        {
            get;
            set;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Engine
{
    /// <summary>
    /// 参数选项
    /// </summary>
    internal sealed class ParameterOptions
    {
        private bool includeOrderBy = true;
        private bool includeRowSelection = true;
        private bool includeSelectList = true;

        /// <summary>
        /// 是否包含排序子句
        /// </summary>
        public bool IncludeOrderBy
        {
            get { return includeOrderBy; }
            set { includeOrderBy = value; }
        }

        /// <summary>
        /// 是否包含行选择
        /// </summary>
        public bool IncludeRowSelection
        {
            get { return includeRowSelection; }
            set { includeRowSelection = value; }
        }

        /// <summary>
        /// 是否包含选择列表
        /// </summary>
        public bool IncludeSelectList
        {
            get { return includeSelectList; }
            set { includeSelectList = value; }
        }
    }
}

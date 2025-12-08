using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Importable
{
    /// <summary>
    /// 实际导入时的导入项信息（如：位置等）
    /// </summary>
    public sealed class ImportionSourceItem
    {
        /// <summary>
        /// 项名
        /// </summary>
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// 索引位置
        /// </summary>
        public int Index
        {
            get;
            set;
        }

        /// <summary>
        /// 列跨度（针对动态列而言）
        /// </summary>
        public int Colspan
        {
            get;
            set;
        }
    }
}

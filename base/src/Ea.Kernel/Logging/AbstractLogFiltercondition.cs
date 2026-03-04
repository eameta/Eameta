using Ea.PlainSerialization;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractLogFiltercondition
    {
        /// <summary>
        /// 备份名（为空表示当前活动日志）
        /// </summary>
        public string BackupName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public DateTime Start
        {
            get;
            set;
        } = DateTimeUtil.MinValue;

        /// <summary>
        /// 
        /// </summary>
        public DateTime End
        {
            get;
            set;
        } = DateTimeUtil.MaxValue;

        /// <summary>
        /// 本次运行
        /// </summary>
        public bool CurrentRun
        {
            get;
            set;
        }

        /// <summary>
        /// TraceId
        /// </summary>
        public Comb TraceId
        {
            get;
            set;
        }

        /// <summary>
        /// 排序字段
        /// </summary>
        public string OrderField
        {
            get;
            set;
        }

        /// <summary>
        /// 是否逆序排序
        /// </summary>
        public bool OrderDesc
        {
            get;
            set;
        }
    }
}

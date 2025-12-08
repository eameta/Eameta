using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Meta
{
    /// <summary>
    /// 元数据日志
    /// </summary>
    public sealed class MetaLog
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="storeType"></param>
        /// <param name="id"></param>
        /// <param name="version"></param>
        /// <param name="author"></param>
        /// <param name="dateTime"></param>
        /// <param name="comment"></param>
        public MetaLog(MetaStoreType storeType, Comb id, long version, string author, DateTime dateTime, string comment)
        {
            StoreType = storeType;
            Id = id;
            Version = version;
            Author = author;
            DateTime = dateTime;
            Comment = comment;
        }

        /// <summary>
        /// 
        /// </summary>
        public MetaStoreType StoreType
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public long Version
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Author
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public DateTime DateTime
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Comment
        {
            get;
        }
    }
}

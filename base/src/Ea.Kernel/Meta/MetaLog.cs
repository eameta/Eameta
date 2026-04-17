// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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

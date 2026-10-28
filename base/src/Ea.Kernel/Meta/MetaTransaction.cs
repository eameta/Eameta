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

namespace Ea.Meta
{
    /// <summary>
    /// 元数据变更事务（一次批量修改元数据的任务对应一个事务，事务可能持续较长时间）
    /// </summary>
    public sealed class MetaTransaction
    {
        /// <summary>
        /// 元数据变更事务
        /// </summary>
        /// <param name="storeType"></param>
        /// <param name="id"></param>
        /// <param name="author"></param>
        /// <param name="dateTime"></param>
        /// <param name="comment"></param>
        /// <param name="status"></param>
        public MetaTransaction(MetaStoreType storeType, Comb id, string author, DateTime dateTime, string comment, MetaTransactionStatus status)
        {
            StoreType = storeType;
            Id = id;
            Author = author;
            DateTime = dateTime;
            Comment = comment;
            Status = status;
        }

        /// <summary>
        /// 元数据存储类型
        /// </summary>
        public MetaStoreType StoreType
        {
            get;
        }

        /// <summary>
        /// 事务标识（批量任务的统一关联标识）
        /// </summary>
        public Comb Id
        {
            get;
        }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Author
        {
            get;
        }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime DateTime
        {
            get;
        }

        /// <summary>
        /// 任务描述
        /// </summary>
        public string Comment
        {
            get;
        }

        /// <summary>
        /// 事务状态
        /// </summary>
        public MetaTransactionStatus Status
        {
            get;
        }
    }
}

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
    /// 元数据事务占用项（记录被事务锁定的元数据项）
    /// </summary>
    public sealed class MetaTransactionItem
    {
        /// <summary>
        /// 元数据事务占用项
        /// </summary>
        /// <param name="id"></param>
        /// <param name="transactionId"></param>
        /// <param name="metaId"></param>
        /// <param name="path"></param>
        /// <param name="dateTime"></param>
        public MetaTransactionItem(Comb id, Comb transactionId, Comb metaId, string path, DateTime dateTime)
        {
            Id = id;
            TransactionId = transactionId;
            MetaId = metaId;
            Path = path;
            DateTime = dateTime;
        }

        /// <summary>
        /// 占用项标识
        /// </summary>
        public Comb Id
        {
            get;
        }

        /// <summary>
        /// 事务标识
        /// </summary>
        public Comb TransactionId
        {
            get;
        }

        /// <summary>
        /// 被锁定的元数据项标识
        /// </summary>
        public Comb MetaId
        {
            get;
        }

        /// <summary>
        /// 被锁定的元数据项路径
        /// </summary>
        public string Path
        {
            get;
        }

        /// <summary>
        /// 锁定时间
        /// </summary>
        public DateTime DateTime
        {
            get;
        }
    }
}

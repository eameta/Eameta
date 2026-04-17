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
using System.Text;

namespace Ea
{
    /// <summary>
    /// 空事务（用于一些没有必要启用事务的情况，如：只读情况下的数据库存取器）
    /// </summary>
    public sealed class EmptyTransaction : ITransaction
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly EmptyTransaction Instance = new EmptyTransaction();

        /// <summary>
        /// 注册本次事务影响到的所有缓存标签
        /// </summary>
        /// <param name="cacheTags"></param>
        public void DirtyCache( ICollection<string> cacheTags )
        {
        }

        /// <summary>
        /// 提交事务
        /// </summary>
        public void Commit()
        {
        }

        /// <summary>
        /// 回滚事务
        /// </summary>
        public void Rollback()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
        }
    }
}

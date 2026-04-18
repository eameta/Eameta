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

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractInterceptor: IInterceptor
    {
        /// <summary>
        /// 插入数据前调用
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="args"></param>
        /// <returns>是否执行插入</returns>
        public virtual bool OnInserting(IDao dao, InterceptorEventArgs args)
        {
            return true;
        }

        /// <summary>
        /// 插入数据后调用
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="args"></param>
        public virtual void OnInserted(IDao dao, InterceptorEventArgs args)
        {
        }

        /// <summary>
        /// 更新数据前调用
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="args"></param>
        /// <returns>是否执行插入</returns>
        public virtual bool OnUpdating(IDao dao, InterceptorEventArgs args)
        {
            return true;
        }

        /// <summary>
        /// 更新数据后调用
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="args"></param>
        public virtual void OnUpdated(IDao dao, InterceptorEventArgs args)
        {
        }

        /// <summary>
        /// 删除数据前调用
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="args"></param>
        /// <returns>是否执行插入</returns>
        public virtual bool OnDeleting(IDao dao, InterceptorEventArgs args)
        {
            return true;
        }

        /// <summary>
        /// 删除数据后调用
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="args"></param>
        public virtual void OnDeleted(IDao dao, InterceptorEventArgs args)
        {
        }
    }
}

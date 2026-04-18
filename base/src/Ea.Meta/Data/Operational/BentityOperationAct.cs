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

using Ea.Acting;
using Ea.Data.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BentityOperationAct<T>: Act where T: BentityOperation
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="operation"></param>
        /// <param name="dataId"></param>
        protected BentityOperationAct(T operation, Comb dataId)
        {
            Operation = operation;
            DataId = dataId;
        }

        /// <summary>
        /// 
        /// </summary>
        protected T Operation
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected Comb DataId
        {
            get;
            private set;
        }
    }
}

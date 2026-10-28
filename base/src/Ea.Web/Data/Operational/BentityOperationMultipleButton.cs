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

using Ea.Authorization;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Web.Operational;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Data.Operational
{
    /// <summary>
    /// 操作多次按钮基类
    /// </summary>
    public abstract class BentityOperationMultipleButton<T>: OperationMultipleButton<T>, IBentityOperationControl, IEntityReadonlyControl where T: BentityOperation
    {
        /// <summary>
        /// 
        /// </summary>
        public BentityOperationMultipleButton()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        protected BentityOperationMultipleButton(DataResourceCreatingType dataResourceCreatingType) : base(dataResourceCreatingType)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string EntityName
        {
            get
            {
                if (OperationId.IsEmpty || !HasRunningContext())
                {
                    return null;
                }
                return Operation.EntityName;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        internal protected Bentity Bentity
        {
            get { return Operation.Bentity; }
        }
    }
}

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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Xml;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("99d77403-91ae-41cc-a5e3-0cfd7b94c39f")] //0374d799ae91cc41a5e30cfd7b94c39f
    public sealed class OperationInterface
    {
        private List<BentityOperation> operations = new List<BentityOperation>();

        /// <summary>
        /// 
        /// </summary>
        public OperationInterface()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        public OperationInterface(Type type)
        {
            Type = type;
        }

        /// <summary>
        /// 接口类型
        /// </summary>
        public Type Type
        {
            get;
            set;
        }

        /// <summary>
        /// 默认操作标识
        /// </summary>
        public Comb DefaultOperationId
        {
            get;
            set;
        }

        /// <summary>
        /// 默认操作
        /// </summary>
        [XmlIgnore]
        public BentityOperation DefaultOperation
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operation"></param>
        internal void RegisterOperation(BentityOperation operation)
        {
            operations.Add(operation);
            if (DefaultOperationId == operation.Id)
            {
                DefaultOperation = operation;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        internal void InternalInitialize()
        {
            if (DefaultOperation == null)
            {
                if (operations.Count > 0)
                {
                    DefaultOperation = operations[0];
                    DefaultOperationId = DefaultOperation.Id;
                }
                else
                {
                    DefaultOperationId = Comb.Empty;
                }
            }
        }
    }
}

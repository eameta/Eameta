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

using Ea.Data.Operational;
using Ea.Operational;
using Ea.Web.Operational;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MutateOperationFilter : OperationFilter
    {
        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="args"></param>
        public override void AppendArgs(Kernel kernel, Stack<string> args)
        {
            base.AppendArgs(kernel, args);
            args.Push(EntityName??String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="args"></param>
        public override void LoadArgs(Kernel kernel, Stack<string> args)
        {
            base.LoadArgs(kernel, args);
            EntityName = args.Pop();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="operation"></param>
        /// <returns></returns>
        public override bool IsMatch(IRunningContext runningContext, Operation operation)
        {
            if (!operation.IsApi || !(operation is AddOperation || operation is ModifyOperation || operation is DeleteOperation))
            {
                return false;
            }
            return String.IsNullOrEmpty(EntityName) || ((BentityOperation)operation).EntityName == EntityName;
        }
    }
}

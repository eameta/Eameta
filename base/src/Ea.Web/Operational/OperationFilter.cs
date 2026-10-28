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

using Ea.Operational;
using Ea.PlainSerialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Operational
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class OperationFilter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="args"></param>
        public virtual void LoadArgs(Kernel kernel, Stack<string> args)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="args"></param>
        public virtual void AppendArgs(Kernel kernel, Stack<string> args)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="operation"></param>
        /// <returns></returns>
        public abstract bool IsMatch(IRunningContext runningContext, Operation operation);

        /// <summary>
        /// 
        /// </summary>
        public sealed class PlainSerializer : AbstractPlainSerializer<OperationFilter>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override OperationFilter Deserialize(Kernel kernel, string text)
            {
                string[] array = Plain.DeserializeStringArray(text);
                Stack<string> args = new Stack<string>(array);
                Type filterType = kernel.Plain.Deserialize<Type>(args.Pop());
                OperationFilter filter = kernel.CreateInstance<OperationFilter>(filterType);
                filter.LoadArgs(kernel, args);
                return filter;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, OperationFilter value)
            {
                Stack<string> args = new Stack<string>();
                value.AppendArgs(kernel, args);
                args.Push(Plain.Serialize(value.GetType()));
                return Plain.Serialize(args.Reverse<string>().ToArray());
            }
        }
    }
}

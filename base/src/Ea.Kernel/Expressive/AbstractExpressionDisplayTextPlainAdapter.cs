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

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class AbstractExpressionDisplayTextPlainAdapter<T>: IExpressionDisplayTextPlainAdapter where T: ExpressionDisplayText
    {
        /// <summary>
        /// 显示文本类型
        /// </summary>
        public Type Type
        {
            get { return typeof(T); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        void IExpressionDisplayTextPlainAdapter.Write(IRunningContext runningContext, ExpressionResource resource, ExpressionDisplayText displayText, StringBuilder writer)
        {
            Write(runningContext, resource, (T)displayText, writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        /// <param name="options"></param>
        void IExpressionDisplayTextPlainAdapter.Write(IRunningContext runningContext, ExpressionResource resource, ExpressionDisplayText displayText, StringBuilder writer, ExpressionDisplayOptions options)
        {
            Write(runningContext, resource, (T)displayText, writer, options);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        protected abstract void Write(IRunningContext runningContext, ExpressionResource resource, T displayText, StringBuilder writer);

        /// <summary>
        /// 写入友好文本（纯文本，带显示选项）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="displayText"></param>
        /// <param name="writer"></param>
        /// <param name="options"></param>
        /// <remarks>默认忽略显示选项，直接调用不带选项的版本。</remarks>
        protected virtual void Write(IRunningContext runningContext, ExpressionResource resource, T displayText, StringBuilder writer, ExpressionDisplayOptions options)
        {
            Write(runningContext, resource, displayText, writer);
        }
    }
}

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

using Ea.Web;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractExpressionPattern: IExpressionPattern
    {
        private IList<Type> supportTypes;

        /// <summary>
        /// 
        /// </summary>
        IEnumerable<Type> IExpressionPattern.SupportTypes
        {
            get { return supportTypes ??= GetSupportTypes(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private IList<Type> GetSupportTypes()
        {
            List<Type> list = new List<Type>();
            AddSupportTypes(list);
            return list.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="types"></param>
        protected abstract void AddSupportTypes(List<Type> types);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        bool IExpressionPattern.IsMatch(IRunningContext runningContext, ExpressionResource resource, Expression expression)
        {
            return IsMatch(runningContext, resource, expression);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="expression"></param>
        /// <returns></returns>
        protected abstract bool IsMatch(IRunningContext runningContext, ExpressionResource resource, Expression expression);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="flattenedExpression"></param>
        /// <param name="writer"></param>
        void IExpressionPattern.WriteDisplay(IRunningContext runningContext, ExpressionResource resource, FlattenedExpression flattenedExpression, HtmlWriter writer)
        {
            WriteDisplay(runningContext, resource, flattenedExpression, writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="flattenedExpression"></param>
        /// <param name="writer"></param>
        protected virtual void WriteDisplay(IRunningContext runningContext, ExpressionResource resource, FlattenedExpression flattenedExpression, HtmlWriter writer)
        {
            WriteDisplay(runningContext, resource, flattenedExpression, (TextWriter)writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="flattenedExpression"></param>
        /// <param name="writer"></param>
        void IExpressionPattern.WriteDisplay(IRunningContext runningContext, ExpressionResource resource, FlattenedExpression flattenedExpression, StringWriter writer)
        {
            WriteDisplay(runningContext, resource, flattenedExpression, writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="flattenedExpression"></param>
        /// <param name="writer"></param>
        protected virtual void WriteDisplay(IRunningContext runningContext, ExpressionResource resource, FlattenedExpression flattenedExpression, TextWriter writer)
        {
            ExpressionDisplayTextPlain.GetInstance(runningContext.Kernel)
                .Write(runningContext, resource, flattenedExpression.Expression, writer, ExpressionDisplayOptions.Default);
        }
    }
}

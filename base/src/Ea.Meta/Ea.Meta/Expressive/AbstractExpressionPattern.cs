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

using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyExpressionView<TData> : AbstractExpressionView
    {
        /// <summary>
        /// 
        /// </summary>
        public PropertyExpressionView()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyExpressionView(string propertyName)
        {
            this.PropertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PropertyName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            TData target = DataContext.Get<TData>(DataName);
            InitialValue = Eval.Do<Expression>(Kernel, target, PropertyName);

            base.PreRender();
        }
    }
}

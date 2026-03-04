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
    public sealed class PropertyOrdersView<TData> : AbstractOrdersView
    {
        private string propertyName;
        private string dataName;

        /// <summary>
        /// 
        /// </summary>
        public PropertyOrdersView()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyOrdersView(string propertyName)
        {
            this.propertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PropertyName
        {
            get { return propertyName; }
            set { propertyName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string DataName
        {
            get { return dataName; }
            set { dataName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            TData target = DataContext.Get<TData>(dataName);
            InitialValue = Eval.Do<OrderCollection>(Kernel, target, propertyName);

            base.PreRender();
        }
    }
}

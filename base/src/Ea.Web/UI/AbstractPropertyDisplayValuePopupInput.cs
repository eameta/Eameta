using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    public abstract class AbstractPropertyDisplayValuePopupInput<TData, TValue>: AbstractValueDisplayPopupInput<TValue>
    {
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
        /// <returns></returns>
        protected override TValue GetInitialValue()
        {
            TData data = DataContext.Get<TData>(DataName);
            return Eval.Do<TValue>(Kernel, data, PropertyName);
        }
    }
}

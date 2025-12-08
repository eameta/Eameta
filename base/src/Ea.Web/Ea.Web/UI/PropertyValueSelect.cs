using System.Collections.Generic;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    public class PropertyValueSelect<TData, TValue>: AbstractPropertySelect<TData,TValue>
    {
        private Func<IEnumerable<ControlDataItem<TValue>>> optionsHandler;
        private bool optionsCreated;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyValueSelect(string propertyName)
            : base(propertyName)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Func<IEnumerable<ControlDataItem<TValue>>> OptionsHandler
        {
            get { return optionsHandler; }
            set { optionsHandler = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public PropertyValueSelect<TData, TValue> SetOptionsHandler(Func<IEnumerable<ControlDataItem<TValue>>> value)
        {
            OptionsHandler = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void OnBeforeGetCurrentValue()
        {
            base.OnBeforeGetCurrentValue();
            EnsureOptionCreated();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            EnsureOptionCreated();
        }

        /// <summary>
        /// 
        /// </summary>
        private void EnsureOptionCreated()
        {
            if (optionsCreated)
            {
                return;
            }

            foreach (ControlDataItem<TValue> option in OptionsHandler())
            {
                Options.Add(option);
            }
            optionsCreated = true;
        }
    }
}

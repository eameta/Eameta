using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PropertyEnumSelect<TData, TValue>: AbstractHtmlSelect<TValue>
    {
        private bool optionsInitialized;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyEnumSelect(string propertyName)
        {
            PropertyName = propertyName;
            SortEnable = false;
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
        private void EnsureOptions()
        {
            if (optionsInitialized || Options.Count > 0)
            {
                return;
            }

            foreach (TValue optionValue in Enum.GetValues(typeof(TValue)))
            {
                Options.Add(new ControlDataItem<TValue>(GetString(optionValue) ?? optionValue.ToString(), optionValue));
            }
            optionsInitialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void OnBeforeGetCurrentValue()
        {
            base.OnBeforeGetCurrentValue();
            EnsureOptions();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            EnsureOptions();

            TData target = DataContext.Get<TData>(DataName);
            object value = Eval.Do(Kernel, target, PropertyName);
            if (value != null)
            {
                InitialValue = (TValue)value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            TData target = DataContext.Get<TData>(DataName);

            TValue value;
            if (!TryGetPostBackValue(out value))
            {
                if (NonselectOptionEnable)
                {
                    Eval.SetProperty(Kernel, target, PropertyName, null);
                }
                return;
            }

            Eval.SetProperty(Kernel, target, PropertyName, value);
        }
    }
}

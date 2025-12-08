using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PropertyInt32RangeSelect<TData>: AbstractHtmlSelect<int>
    {
        private bool optionsInitialized;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyInt32RangeSelect(string propertyName)
        {
            PropertyName = propertyName;
            SortEnable = false;
            EnhancePluginEnable = false;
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
        public int Start
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int End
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

            for (int i = Start; i <= End; i++)
            {
                Options.Add(new ControlDataItem<int>(i.ToString(), i));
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
            int value = Eval.Do<int>(Kernel, target, PropertyName);
            InitialValue = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            TData target = DataContext.Get<TData>(DataName);

            int value;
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

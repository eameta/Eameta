using System;
using Ea.Data;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PropertyEnumRadioList<TData, TValue>: RadioList<TValue>, INamingContainer
    {
        private string dataName;
        private string propertyName;

        private bool initialValueAssigned;

        /// <summary>
        /// 
        /// </summary>
        public PropertyEnumRadioList()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyEnumRadioList(string propertyName)
        {
            this.propertyName = propertyName;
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
        public string PropertyName
        {
            get { return propertyName; }
            set { propertyName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override TValue InitialValue
        {
            get
            {
                EnsureInitialValue();
                return base.InitialValue;
            }
            set { base.InitialValue = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override bool InitialValueIsNull
        {
            get
            {
                EnsureInitialValue();
                return base.InitialValueIsNull;
            }
            set { base.InitialValueIsNull = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        private void EnsureInitialValue()
        {
            if (initialValueAssigned)
            {
                return;
            }

            // 初始化中时，需要的数据不一定存在
            if (DataContextIsInitializing)
            {
                if (!DataContext.Contains<TData>(DataName))
                {
                    return;
                }
            }

            TData target = GetData();
            InitialValue = Eval.Do<TValue>(Kernel, target, PropertyName);
            initialValueAssigned = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private TData GetData()
        {
            return DataContext.Get<TData>(DataName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        protected override TValue GetInitialValue(DataContext parent, DataContext current)
        {
            TData data = DataContext.Get<TData>(DataName);
            return Eval.Do<TValue>(Kernel, data, PropertyName);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            foreach (object single in Enum.GetValues(typeof(TValue)))
            {
                HtmlInputRadio radio = new HtmlInputRadio()
                    .SetValue(Kernel.Plain.Serialize(single))
                    .SetEnableDefaultCssName(false)
                    .As<HtmlInputRadio>();
                if (IsPostBackOnChanged)
                {
                    radio.AddAttribute(HtmlAttribute.Onclick, Script.GetPostBackJs(null));
                }
                radio.WrapLable(GetString(single), true)
                    .AppendTo(Controls);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            TData data = DataContext.Get<TData>(DataName);
            if (TryGetPostBackValue(out TValue value))
            {
                Eval.SetProperty(Kernel, data, PropertyName, GetPostBackValue());
            }
        }
    }
}

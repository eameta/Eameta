using System;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    public abstract class AbstractPropertySelect<TData, TValue> : AbstractHtmlSelect<TValue>
    {
        private bool initialValueAssigned;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        protected AbstractPropertySelect(string propertyName)
        {
            PropertyName = propertyName;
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
        protected TData GetData()
        {
            return DataContext.Get<TData>(DataName);
        }

        #region IDataCollect 接口

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            TValue value;
            if (!TryGetPostBackValue(out value))
            {
                return;
            }

            TData target = DataContext.Get<TData>(DataName);
            Eval.SetProperty(Kernel, target, PropertyName, value);
        }

        #endregion
    }
}
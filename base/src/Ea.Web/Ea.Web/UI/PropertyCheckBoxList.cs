using System.Collections.Generic;
using Ea.Data;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PropertyCheckBoxList<T, V> : AbstractCheckBoxList<V>
    {
        /// <summary>
        /// 
        /// </summary>
        public PropertyCheckBoxList()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyCheckBoxList(string propertyName)
        {
            PropertyName = propertyName;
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
        public string PropertyName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public event System.Action<List<ControlDataItem<V>>, DataContext> PrepareControlDataItems;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            List<ControlDataItem<V>> dataItems = new List<ControlDataItem<V>>();
            PrepareControlDataItems?.Invoke(dataItems, current);
            current.SetMulti(dataItems);

            T data = current.Get<T>(DataName);
            V[] initialValue = Eval.Do<V[]>(Kernel, data, PropertyName);
            SetCheckBoxListOptions(current, initialValue ?? new V[0]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            T data = DataContext.Get<T>(DataName);
            Eval.SetProperty(Kernel, data, PropertyName, GetPostBackValue() ?? new V[0]);
        }
    }
}
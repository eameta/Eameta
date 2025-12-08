using System.Collections.Generic;
using Ea.Data;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PropertyEnumCheckBoxList<T, V> : AbstractCheckBoxList<V>
    {
        /// <summary>
        /// 
        /// </summary>
        public PropertyEnumCheckBoxList()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyEnumCheckBoxList(string propertyName)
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
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            List<ControlDataItem<V>> dataItems = new List<ControlDataItem<V>>();
            foreach (object single in EnumUtil.GetSingles(typeof(V)))
            {
                dataItems.Add(new ControlDataItem<V>(GetString(single), (V) single));
            }
            current.SetMulti(dataItems);

            T data = current.Get<T>(DataName);
            object initialValue = Eval.Do(Kernel, data, PropertyName);
            SetCheckBoxListOptions(current, EnumUtil.Split((V)initialValue));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            T data = DataContext.Get<T>(DataName);
            Eval.SetProperty(Kernel, data, PropertyName, EnumUtil.Combine(GetPostBackValue() ?? new V[0]));
        }
    }
}
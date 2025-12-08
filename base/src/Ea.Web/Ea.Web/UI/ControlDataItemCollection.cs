using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    public sealed class ControlDataItemCollection<TValue> : IEnumerable<ControlDataItem<TValue>>
    {
        private readonly List<ControlDataItem<TValue>> list = new List<ControlDataItem<TValue>>();
        private bool sorted = false;

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return list.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="option"></param>
        public void Add(ControlDataItem<TValue> option)
        {
            ArgumentValidation.CheckNull(nameof(option), option);
            list.Add(option);
            sorted = false;
        }

        /// <summary>
        /// 
        /// </summary>
        public void EnsureSorted()
        {
            if (sorted)
            {
                return;
            }

            sorted = true;
            list.Sort(delegate(ControlDataItem<TValue> item1, ControlDataItem<TValue> item2)
            {
                int result = string.Compare(item1.Group, item2.Group, true, CultureInfo.CurrentUICulture);
                if(result != 0)
                {
                    return result;
                }
                return string.Compare(item1.Text, item2.Text, false, CultureInfo.CurrentUICulture);
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool Contains(TValue value)
        {
            foreach(ControlDataItem<TValue> option in list)
            {
                if (Equals(value, option.Value))
                {
                    return true;
                }
            }
            return false;
        }

        #region IEnumerable<SelectOption<TValue>> 接口成员

        IEnumerator<ControlDataItem<TValue>> IEnumerable<ControlDataItem<TValue>>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion
    }
}

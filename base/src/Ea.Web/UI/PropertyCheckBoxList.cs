// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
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

using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Ea.Collections;
using Ea.Data;
using Ea.Emit;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PropertyDropdownCheckBoxList<TData, TValue>: AbstractDropdownCheckBoxList<TValue>, IDataControl
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyDropdownCheckBoxList(string propertyName)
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
        /// <param name="value"></param>
        /// <returns></returns>
        public PropertyDropdownCheckBoxList<TData, TValue> SetDataName(string value)
        {
            DataName = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            TData data = current.Get<TData>(DataName);
            object initialValue = Eval.Do(Kernel, data, PropertyName);
            SetCheckBoxListOptions(current, (IEnumerable) initialValue);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            TData data = DataContext.Get<TData>(DataName);
            TValue[] values;
            if (TryGetPostBackValue(out values))
            {
                try
                {
                    Eval.SetProperty(Kernel, data, PropertyName, values);
                }
                catch (EmitException)
                {
                    object collection = Eval.Do(Kernel, data, PropertyName);
                    if (collection is IClearBatchAdd)
                    {
                        ((IClearBatchAdd)collection).Clear();
                        ((IClearBatchAdd)collection).BatchAdd(values);
                    }
                    else
                    {
                        throw;
                    }
                }
            }
        }
    }
}

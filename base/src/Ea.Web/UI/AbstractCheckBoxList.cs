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
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractCheckBoxList<T>: Control, INamingContainer
    {
        private readonly Repeater repeater;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractCheckBoxList()
            : base(DataResourceCreatingType.InheritClearMulti)
        {
            Controls.Add(repeater = new Repeater());
            repeater.ItemGroupCreate += ItemGroupCreate;
        }

        /// <summary>
        /// 
        /// </summary>
        public T[] InitialCheckedValues
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool Inline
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
            SetCheckBoxListOptions(current, InitialCheckedValues);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataContext"></param>
        /// <param name="initialValues"></param>
        protected void SetCheckBoxListOptions(DataContext dataContext, IEnumerable<T> initialValues)
        {
            HashSet<string> hashSet = new HashSet<string>();
            if (initialValues != null)
            {
                foreach (T value in initialValues)
                {
                    hashSet.Add(Kernel.Plain.Serialize(value));
                }
            }
            dataContext.Set(new CheckBoxListOptions(UniqueId, hashSet));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<CheckBoxListOptions>().AddMulti<ControlDataItem<T>>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <param name="groupIndex"></param>
        void ItemGroupCreate(ControlCollection container, int groupIndex)
        {
            RepeaterItem repeaterItem = new RepeaterItem(groupIndex);
            container.Add(repeaterItem);

            HtmlInputCheckBox checkBox = new HtmlInputCheckBox();
            checkBox.AddDataBinding<ControlDataItem<T>>(delegate(Control control, ControlDataItem<T> dataItem)
                                                                          {
                                                                              //
                                                                              control.As<HtmlInputCheckBox>().Value = control.Kernel.Plain.Serialize(dataItem.Value);
            
                                                                          });
            HtmlLabel label = new HtmlLabel();
            label.AddDataBinding<ControlDataItem<T>>(delegate(Control control, ControlDataItem<T> dataItem)
                                                                      {
                                                                          control.As<HtmlLabel>().SetContent(dataItem.Text);
                                                                      });

            checkBox.WrapLabel(label, false, Inline).AppendTo(repeaterItem.Controls);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public T[] GetPostBackValue()
        {
            string[] valueStrings = Form.GetValues(UniqueId);
            if (valueStrings == null)
            {
                return null;
            }

            T[] values = new T[valueStrings.Length];
            for(int i = 0; i < valueStrings.Length; i++)
            {
                values[i] = Kernel.Plain.Deserialize<T>(valueStrings[i]);
            }
            return values;
        }
    }
}

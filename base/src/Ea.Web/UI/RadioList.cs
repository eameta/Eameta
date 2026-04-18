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
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public class RadioList<T>: Control
    {
        private T initialValue;

        /// <summary>
        /// 
        /// </summary>
        public RadioList()
            : base(DataResourceCreatingType.Inherit)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            current.Set(GetRadioListOptions(parent, current));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        protected virtual RadioListOptions GetRadioListOptions(DataContext parent, DataContext current)
        {
            T initialValue = GetInitialValue(parent, current);
            if (IsPostBack)
            {
                if (Form.TryGetString(UniqueId, out string postBackValueString))
                {
                    initialValue = Kernel.Plain.Deserialize<T>(postBackValueString);
                }
            }
            return new RadioListOptions(UniqueId, initialValue == null ? null : Kernel.Plain.Serialize(initialValue));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        protected virtual T GetInitialValue(DataContext parent, DataContext current)
        {
            return default(T);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<RadioListOptions>();
        }

        /// <summary>
        /// 初始值
        /// </summary>
        [XmlIgnore]
        public virtual T InitialValue
        {
            get { return initialValue; }
            set
            {
                initialValue = value;
                InitialValueIsNull = false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public virtual bool InitialValueIsNull
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 选项改变时自动回发
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsPostBackOnChanged
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public T GetCurrentValue()
        {
            if (IsPostBack)
            {
                return GetPostBackValue();
            }
            else
            {
                return InitialValue;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public T GetPostBackValue()
        {
            string valueString = Form.GetString(UniqueId);
            if (valueString == null)
            {
                return default(T);
            }

            return Kernel.Plain.Deserialize<T>(valueString);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGetPostBackValue(out T value)
        {
            if (Form.TryGetString(UniqueId, out string valueString))
            {
                value = Kernel.Plain.Deserialize<T>(valueString);
                return true;
            }

            value = default(T);
            return false;
        }
    }
}

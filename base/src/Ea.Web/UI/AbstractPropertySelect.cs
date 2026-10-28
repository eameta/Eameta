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
        private bool initialValuesAssigned;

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
        public override TValue[] InitialValues
        {
            get
            {
                EnsureInitialValues();
                return base.InitialValues;
            }
            set => base.InitialValues = value;
        }

        /// <summary>
        /// 
        /// </summary>
        private void EnsureInitialValues()
        {
            if (initialValuesAssigned)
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
            InitialValues = Eval.Do<TValue[]>(Kernel, target, PropertyName);
            initialValuesAssigned = true;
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
            if (Multiple)
            {
                TValue[] value;
                if (!TryGetPostBackValue(out value))
                {
                    return;
                }

                TData target = DataContext.Get<TData>(DataName);
                Eval.SetProperty(Kernel, target, PropertyName, value);
            }
            else
            {
                TValue value;
                if (!TryGetPostBackValue(out value))
                {
                    return;
                }

                TData target = DataContext.Get<TData>(DataName);
                Eval.SetProperty(Kernel, target, PropertyName, value);
            }
        }

        #endregion
    }
}
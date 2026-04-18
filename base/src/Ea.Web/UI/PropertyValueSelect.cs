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

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    public class PropertyValueSelect<TData, TValue>: AbstractPropertySelect<TData,TValue>
    {
        private Func<IEnumerable<ControlDataItem<TValue>>> optionsHandler;
        private bool optionsCreated;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyValueSelect(string propertyName)
            : base(propertyName)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Func<IEnumerable<ControlDataItem<TValue>>> OptionsHandler
        {
            get { return optionsHandler; }
            set { optionsHandler = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public PropertyValueSelect<TData, TValue> SetOptionsHandler(Func<IEnumerable<ControlDataItem<TValue>>> value)
        {
            OptionsHandler = value;
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void OnBeforeGetCurrentValue()
        {
            base.OnBeforeGetCurrentValue();
            EnsureOptionCreated();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            EnsureOptionCreated();
        }

        /// <summary>
        /// 
        /// </summary>
        private void EnsureOptionCreated()
        {
            if (optionsCreated)
            {
                return;
            }

            foreach (ControlDataItem<TValue> option in OptionsHandler())
            {
                Options.Add(option);
            }
            optionsCreated = true;
        }
    }
}

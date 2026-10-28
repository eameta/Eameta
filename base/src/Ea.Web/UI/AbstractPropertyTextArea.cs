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

using Ea.Data;

namespace Ea.Web.UI
{
    /// <summary>
    /// 属性值编辑框基类（自动绑定属性值，并提供数据收集接口）
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    public abstract class AbstractPropertyTextArea<TData, TValue> : AbstractHtmlTextAreaValue<TValue>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        protected AbstractPropertyTextArea(string propertyName)
        {
            this.PropertyName = propertyName;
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
        protected internal override void PreRender()
        {
            base.PreRender();

            TData target = DataContext.Get<TData>(DataName);
            InitialValue = Eval.Do<TValue>(Kernel, target, PropertyName);
        }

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
    }
}
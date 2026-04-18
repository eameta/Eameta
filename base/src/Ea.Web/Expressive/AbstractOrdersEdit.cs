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

using System.Text;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Json;
using Ea.Expressive;
using Ea.Web.UI;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractOrdersEdit : Control
    {
        private readonly HtmlInputString ordersInput;
        private OrderCollection initialValue;
        private ExpressionResource editExpressionResource;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractOrdersEdit(): base(DataResourceCreatingType.Inherit)
        {
            Controls.Add(ordersInput = new HtmlInputString(HtmlInputType.Hidden));
            ordersInput.IsShowClientId = true;
        }

        /// <summary>
        /// 初始值
        /// </summary>
        public OrderCollection InitialValue
        {
            get { return initialValue; }
            set { initialValue = value; }
        }

        /// <summary>
        /// 表达式资源
        /// </summary>
        public ExpressionResource EditExpressionResource
        {
            get { return editExpressionResource; }
            set { editExpressionResource = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);
            OrdersEditOptions options = new OrdersEditOptions(ClientId);
            current.Set(options);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<OrdersEditOptions>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            ordersInput.InitialValue = InitialValue == null ? null : InitialValue.ToString();
            JavascriptBuilder jsBuilder = new JavascriptBuilder()
                .Append("new Ea.OrdersEdit(")
                .String(ClientId)
                .CommaString(ordersInput.ClientId)
                .CommaString(Kernel.Plain.Serialize(EditExpressionResource))
                .Comma(BuildOptions())
                .Append(");");
            Script.RegisterAfterJs(jsBuilder);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual JsonDictionary BuildOptions()
        {
            return new JsonDictionary();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        public OrderCollection GetPostBackValue(OrderCollection defaultValue)
        {
            string ordersString;
            if (ordersInput.TryGetPostBackValue(out ordersString))
            {
                return Order.Parse(Kernel, ordersString);
            }
            return defaultValue;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="orders"></param>
        /// <returns></returns>
        public bool TryGetPostBackValue(out OrderCollection orders)
        {
            string ordersString;
            if (ordersInput.TryGetPostBackValue(out ordersString))
            {
                orders = Order.Parse(Kernel, ordersString);
                return true;
            }

            orders = null;
            return false;
        }
    }
}
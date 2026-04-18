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
using System.Text;
using Ea.Expressive;
using Ea.Web.UI;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 表达式查看控件基类
    /// </summary>
    public abstract class AbstractOrdersView: Control
    {
        private Literal literal;
        private OrderCollection initialValue;
        private ExpressionResource editExpressionResource;
        
        /// <summary>
        /// 
        /// </summary>
        protected AbstractOrdersView()
        {
            Controls.Add(literal = new Literal());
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
        protected internal override void PreRender()
        {
            base.PreRender();

            if (InitialValue != null)
            {
                try
                {
                    literal.Value = ExpressionDisplayTextPlain.Get(RunningContext, EditExpressionResource, InitialValue, ExpressionDisplayOptions.Default);
                }
                catch(Exception ex)
                {
                    literal.Value = EaException.Brief(ex);
                    Register(ex);
                }
            }
        }
    }
}

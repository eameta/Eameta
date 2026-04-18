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
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Expressive;
using Ea.Meta;
using Ea.Text;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("abd77403-65a9-495b-881f-9397a27c3ae2")] //0374d7aba9655b49881f9397a27c3ae2
    public sealed class HtmlAttributeItem: SecondaryMetaModelWithCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        public HtmlAttributeItem()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public HtmlAttributeItem( HtmlAttribute key, string value )
        {
            Key = key;
            Value = value;
            Id = Comb.NewComb();
            Auto = true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public HtmlAttributeItem( string name, string value )
        {
            Name = name;
            Value = value;
            Id = Comb.NewComb();
            Auto = true;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public HtmlAttributeItemCollection Container
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override IMetaModel ParentModel => Container?.Owner;

        /// <summary>
        /// 
        /// </summary>
        public HtmlAttributes Parent => Container?.Owner;

        /// <summary>
        /// 先决条件
        /// </summary>
        public Expression Precondition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public HtmlAttribute? Key
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string Name
        {
            get;
            set;
        }

        public string KeyOrName
        {
            get => Key.HasValue ? Key.Value.ToString() : Name;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Value
        {
            get;
            set;
        }

        /// <summary>
        /// 动态计算
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool Evaluable
        {
            get;
            set;
        }

        /// <summary>
        /// 自动生成（本项为自动生成，不序列化）
        /// </summary>
        public bool Auto
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        /// <param name="writer"></param>
        internal void RenderAddAttribute( IRunningContext runningContext, Control control, HtmlWriter writer )
        {
            Debug.Assert( runningContext != null );
            Debug.Assert( writer != null );

            ExpressionContext expressionContext = null;
            if (!Expression.IsNullOrEmpty(Precondition) && control != null && !control.IsDesigningControl)
            {
                expressionContext = control.CreateExpressionContext();
                if (!Precondition.Evaluate<bool>(runningContext, expressionContext))
                {
                    // 不符合先决条件
                    return;
                }
            }

            if ( string.IsNullOrEmpty( Name ) )
            {
                if (Key.HasValue)
                {
                    writer.AddAttribute(Key.Value, GetValue(runningContext, expressionContext, control));
                }
            }
            else
            {
                writer.AddAttribute( Name, GetValue(runningContext, expressionContext, control) );
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="control"></param>
        /// <returns></returns>
        private string GetValue(IRunningContext runningContext, ExpressionContext expressionContext, Control control)
        {
            if (!Evaluable || control.IsDesigningControl || !DynamicText.ContainsExpression(Value))
            {
                return Value;
            }

            if (expressionContext == null)
            {
                expressionContext = control.CreateExpressionContext();
            }

            return new DynamicText(Value).Evaluate(runningContext, expressionContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(HtmlAttributes.Items), Id);
        }
    }
}

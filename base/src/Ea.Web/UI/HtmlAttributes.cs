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
using Ea.Acting;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("abd77403-217e-4457-b9d2-82dad7fcc8e8")] //0374d7ab7e215744b9d282dad7fcc8e8
    public sealed class HtmlAttributes: SecondaryMetaModel, IXmlIgnoreDynamic
    {
        private HtmlAttributeItemCollection items;

        /// <summary>
        /// 
        /// </summary>
        public HtmlAttributes()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        internal HtmlAttributes(AbstractHtmlElementControl parent)
        {
            Parent = parent;
        }

        /// <summary>
        /// 
        /// </summary>
        public override IMetaModel ParentModel => Parent;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public AbstractHtmlElementControl Parent
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public HtmlAttributeItemCollection Items
        {
            get { return items ??= new HtmlAttributeItemCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public void Add( string name, string value )
        {
            InnerAdd( new HtmlAttributeItem( name, value ) );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public void Add( HtmlAttribute key, string value )
        {
            InnerAdd( new HtmlAttributeItem( key, value ) );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributeItem"></param>
        public void Add( HtmlAttributeItem attributeItem )
        {
            ArgumentValidation.CheckNull(nameof(attributeItem), attributeItem );
            InnerAdd( attributeItem );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributeItem"></param>
        private void InnerAdd( HtmlAttributeItem attributeItem )
        {
            Items.Add( attributeItem );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        /// <param name="writer"></param>
        public void RenderAddAllAttribute( IRunningContext runningContext, Control control, HtmlWriter writer )
        {
            ArgumentValidation.CheckNull( nameof(runningContext), runningContext );
            ArgumentValidation.CheckNull( nameof(writer), writer );

            foreach ( HtmlAttributeItem item in Items )
            {
                item.RenderAddAttribute( runningContext, control, writer );
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(AbstractHtmlElementControl.Attributes));
        }

        /// <summary>
        /// 
        /// </summary>
        bool IXmlIgnoreDynamic.IsXmlIgnore
        {
            get => Items.Count == 0;
        }
    }
}

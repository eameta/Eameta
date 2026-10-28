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

using Ea.Data.Island;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Data
{
    /// <summary>
    /// 数据岛式数据调序把手控件
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Island))]
    [XmlSerializable]
    [Children]
    [GuidAttribute("385c8903-a040-4e09-83e0-9ff23ebd3b07")] //03895c3840a0094e83e09ff23ebd3b07
    public sealed class IslandEdataSortableHandle: AbstractHtmlContainerElementControl, IEntityControl
    {
        /// <summary>
        /// 
        /// </summary>
        public IslandEdataSortableHandle(): base(HtmlTag.Div)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(Entity))]
        public string EntityName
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

            Edata data = DataContext.Get<Edata>();
            AddAttribute("ea-data-id", data.Id.ToString());
        }
    }
}

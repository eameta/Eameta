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

using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Json;
using Ea.Web.Nav;
using Ea.Web.Responsive;
using Ea.Web.Script;
using Ea.Xml;

namespace Ea.Web.Mold
{
    /// <summary>
    /// 复杂MDI控制页，提供菜单导航和多标签管理
    /// </summary>
    [Presence]
    [XmlSerializable]
    [MultipleResponder]
    [Script(Tags = new string[] { "Ea.Web.Mold.Ea.Mdi.js" })]
    [PageType(PageType.MdiController, FormType.None, DisableDesignEntry = true, PageStyle = PageStyle.None)]
    public abstract class AbstractMdiController<T> : AbstractDesignablePageControl<T> where T: ResponderExtension
    {
        /// <summary>
        /// 多标签页面名称前缀（客户端）
        /// </summary>
        public const string MDI_PREFIX = "mdi_";

        /// <summary>
        /// 菜单树
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(MenuTree))]
        public Comb MenuTreeId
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
            current.Set(new MdiControllerOptions(ClientId));

            MenuTree menuTree = Service<IMenuService>().Get(MenuTreeId);
            MenuItemInstance mii = menuTree.Root.BuildInstance(RunningContext, Request, null);
            current.Set<MenuItemInstance>(mii);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<MdiControllerOptions>().Add<MenuItemInstance>();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            JsonDictionary options = new JsonDictionary()
                .Add("frameNamePrefix", MDI_PREFIX);

            JavascriptBuilder jsBuilder = new JavascriptBuilder("window.").Append(ClientId).Append("=new Ea.Mdi.Center(")
                .Append("new Ea.FrameManager()").Append(".registerForm('").Append(ClientId + "_").Append("')")
                .Comma(options)
                .Append(");");
            Script.RegisterBeforeJs(jsBuilder.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            base.Render(writer);
            writer.AddAttribute(HtmlAttribute.Id, ClientId + "_");
            writer.AddAttribute("method", "post");
            writer.RenderBeginTag(HtmlTag.Form);
            writer.RenderEndTag();
        }
    }
}
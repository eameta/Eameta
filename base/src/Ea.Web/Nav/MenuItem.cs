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
using Ea.Data;
using Ea.Globalization;
using Ea.Meta;
using Ea.Web.Iconic;
using Ea.Xml;

namespace Ea.Web.Nav
{
    /// <summary>
    /// 菜单项基类
    /// </summary>
    public abstract class MenuItem : SecondaryMetaModelWithDisplayNameCombIdentified, ITree
    {
        private MetaMultilingualText displayShortName;
        private MenuItemCollection children;

        /// <summary>
        /// 显示短名
        /// </summary>
        public MetaMultilingualText DisplayShortName
        {
            get { return displayShortName ??= CreateDisplayShortName(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual MetaMultilingualText CreateDisplayShortName()
        {
            return new MetaMultilingualText(this, nameof(DisplayShortName));
        }

        /// <summary>
        /// 图标
        /// </summary>
        public IconKey IconKey
        {
            get;
            set;
        }

        /// <summary>
        /// 获取图标，优先自身的图标，其次用菜单树上的默认图标
        /// </summary>
        /// <returns></returns>
        public IconKey GetIconKey()
        {
            // 优先用自己
            if (IconKey != null)
            {
                return IconKey;
            }

            // 根节点不用图标
            if (Parent == null)
            {
                return null;
            }

            // 用菜单树上的默认图标
            return Tree.ItemDefaultIconKey;
        }

        /// <summary>
        /// 文字之前的Html
        /// </summary>
        [XmlIgnoreValue("")]
        public string AheadHtml
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override IMetaModel ParentModel
        {
            get { return Tree; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(MenuTree.Root), Id);
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public MenuItem Parent
        {
            get;
            internal set;
        }

        /// <summary>
        /// 所属框架
        /// </summary>
        [XmlIgnore]
        public virtual MenuTree Tree
        {
            get { return Parent?.Tree; }
        }

        /// <summary>
        /// 
        /// </summary>
        public MenuItemCollection Children
        {
            get { return children ??= new MenuItemCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public virtual bool IsDirectory
        {
            get { return false; }
        }

        /// <summary>
        /// 获取当前层级
        /// </summary>
        /// <returns></returns>
        public int GetLevel()
        {
            if (Parent == null)
            {
                return 1;
            }
            return Parent.GetLevel() + 1;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return DisplayName.Get(runningContext) ?? base.InnerGetDesigningDisplayName(runningContext);
        }

        /// <summary>
        /// 创建当前菜单的实例，并加入到父实例中
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="parentInstance"></param>
        /// <returns></returns>
        public MenuItemInstance BuildInstance(IRunningContext runningContext, HttpRequest httpRequest, MenuItemInstance parentInstance)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return BuildInstanceImpl(runningContext, httpRequest, parentInstance);
        }

        /// <summary>
        /// 创建当前菜单的实例，并加入到父实例中
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="parentInstance"></param>
        /// <returns></returns>
        internal abstract MenuItemInstance BuildInstanceImpl(IRunningContext runningContext, HttpRequest httpRequest, MenuItemInstance parentInstance);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual MenuItemInstance CreateInstance(IRunningContext runningContext)
        {
            MenuItemInstance instance = this is IMenuRegion ? new MenuRegionInstance() : new MenuItemInstance();
            instance.DisplayName = DisplayName.Get(runningContext);
            instance.DisplayShortName = DisplayShortName.Get(runningContext);
            instance.AheadHtml = AheadHtml;
            instance.IconKey = IconKey ?? Tree.ItemDefaultIconKey;
            instance.Item = this;
            return instance;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="divider"></param>
        /// <returns></returns>
        public string GetDisplayFullName(IRunningContext runningContext, string divider)
        {
            return Parent == null
                         ? DisplayName.Get(runningContext)
                         : string.Concat(Parent.GetDisplayFullName(runningContext, divider), divider, DisplayName.Get(runningContext));
        }

        #region ITree 接口方法

        /// <summary>
        /// 
        /// </summary>
        ITree ITree.Parent
        {
            get { return Parent; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int GetIndex()
        {
            return Parent == null ? -1 : Parent.Children.IndexOf(this);
        }

        /// <summary>
        /// 
        /// </summary>
        ITreeCollection ITree.Children
        {
            get { return Children; }
        }

        #endregion
    }
}
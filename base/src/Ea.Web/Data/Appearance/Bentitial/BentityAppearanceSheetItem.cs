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
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Emit;
using Ea.Meta;
using Ea.UI;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;

namespace Ea.Web.Data.Appearance.Bentitial
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BentityAppearanceSheetItem : SecondaryMetaModelWithCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        public const int COLSPAN_MAX = 12;

        /// <summary>
        /// 
        /// </summary>
        public const int COLSPAN_MIN = 1;

        private Type viewControlType;
        private Type viewDefaultControlType;
        private InstantiateConstructorHandler viewControlCreateHandler;

        private Type editControlType;
        private Type editDefaultControlType;
        private InstantiateConstructorHandler editControlCreateHandler;

        private BentityAppearanceSheet parent;

        /// <summary>
        /// 
        /// </summary>
        public BentityAppearanceSheet Parent
        {
            get { return parent; }
            internal set
            {
                parent = value;
                SetParentMetaModel(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(0)]
        public int Colspan
        {
            get;
            set;
        }

        /// <summary>
        /// 获取跨度
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public int GetColspan(IRunningContext runningContext)
        {
            if (Colspan > 0 && Colspan <= 12)
            {
                return Colspan;
            }

            Grid12Colspan grid12Colspan = GetItemDefaultColspan(runningContext);
            if (grid12Colspan != Grid12Colspan.Auto)
            {
                return Grid12Util.GetColspan(grid12Colspan);
            }

            return Grid12Util.GetColspan(Parent.ItemDefaultColspan);
        }

        /// <summary>
        /// 标签是否隐藏
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool LabelIsHidden
        {
            get;
            set;
        }

        #region 控件类型

        #region 查看控件

        /// <summary>
        /// 指定查看控件类型
        /// </summary>
        public Type ViewControlType
        {
            get { return viewControlType; }
            set { viewControlType = value; }
        }

        /// <summary>
        /// 默认查看控件类型
        /// </summary>
        [XmlIgnore]
        public Type ViewDefaultControlType
        {
            get { return viewDefaultControlType; }
        }

        /// <summary>
        /// 获取查看控件类型（优先用指定类型，其次用默认类型）
        /// </summary>
        /// <returns></returns>
        public Type GetViewControlType()
        {
            return ViewControlType ?? ViewDefaultControlType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="value"></param>
        protected void SetViewDefaultControlType(Kernel kernel, Type value)
        {
            viewDefaultControlType = value;
            Type current = GetViewControlType();
            if (current != null)
            {
                viewControlCreateHandler = ClassEmitCache.GetCache(kernel, current).Constructor;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <returns></returns>
        public Control CreateViewControl(IRunningContext runningContext, bool designing)
        {
            if (ViewPresenceKey != null)
            {
                // 有自定义控件时，优先使用自定义控件
                SnippetPresence snippetPresence = (SnippetPresence)ViewPresenceKey.Get(runningContext);
                Control cust = snippetPresence.CreateRoot(runningContext);
                cust.ReferencingPresenceKey = ViewPresenceKey;
                // 默认转换，不一定符合实际情况
                cust.DataResourceMapping.Items.Add(new DataItemResourceMapping() { Id = Comb.NewComb(), MappedType = typeof(Edata) });
                cust.DataResourceMapping.Items.Add(new DataItemResourceMapping() { Id = Comb.NewComb(), MappedType = typeof(BentityRuntimeAccess) });
                if (designing)
                {
                    snippetPresence.Load(runningContext, cust);
                }
                return cust;
            }

            if (viewControlCreateHandler == null)
            {
                return null;
            }

            Control control = (Control)viewControlCreateHandler();
            InitializeViewControl(runningContext, control);
            return control;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        protected virtual void InitializeViewControl(IRunningContext runningContext, Control control)
        {
        }

        /// <summary>
        /// 直接指定自定义控件，用来取代查看控件
        /// </summary>
        public SnippetPresenceKey ViewPresenceKey
        {
            get;
            set;
        }

        #endregion

        #region 编辑控件

        /// <summary>
        /// 指定编辑控件类型
        /// </summary>
        public Type EditControlType
        {
            get { return editControlType; }
            set { editControlType = value; }
        }

        /// <summary>
        /// 默认编辑控件类型
        /// </summary>
        [XmlIgnore]
        public Type EditDefaultControlType
        {
            get { return editDefaultControlType; }
        }

        /// <summary>
        /// 获取编辑控件类型（优先用指定类型，其次用默认类型）
        /// </summary>
        /// <returns></returns>
        public Type GetEditControlType()
        {
            return EditControlType ?? EditDefaultControlType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="value"></param>
        protected void SetEditDefaultControlType(Kernel kernel, Type value)
        {
            editDefaultControlType = value;
            Type current = GetEditControlType();
            if (current != null)
            {
                editControlCreateHandler = ClassEmitCache.GetCache(kernel, current).Constructor;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <returns></returns>
        public Control CreateEditControl(IRunningContext runningContext, bool designing)
        {
            if (EditPresenceKey != null)
            {
                // 有自定义控件时，优先使用自定义控件
                SnippetPresence snippetPresence = (SnippetPresence)EditPresenceKey.Get(runningContext);
                Control cust = snippetPresence.CreateRoot(runningContext);
                cust.ReferencingPresenceKey = EditPresenceKey;
                cust.DataResourceMapping.Items.Add(new DataItemResourceMapping() { Id = Comb.NewComb(), MappedType = typeof(Edata) });
                cust.DataResourceMapping.Items.Add(new DataItemResourceMapping() { Id = Comb.NewComb(), MappedType = typeof(BentityRuntimeAccess) });
                if (designing)
                {
                    snippetPresence.Load(runningContext, cust);
                }
                return cust;
            }

            if (editControlCreateHandler == null)
            {
                return null;
            }

            Control control = (Control)editControlCreateHandler();
            InitializeEditControl(runningContext, control);
            return control;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control"></param>
        protected virtual void InitializeEditControl(IRunningContext runningContext, Control control)
        {
        }

        /// <summary>
        /// 直接指定自定义控件，用来取代编辑控件
        /// </summary>
        public SnippetPresenceKey EditPresenceKey
        {
            get;
            set;
        }

        #endregion

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual Grid12Colspan GetItemDefaultColspan(IRunningContext runningContext)
        {
            return DesignCustom.Get(runningContext).SheetItemColspan;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void Initialize(IRunningContext runningContext)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(BentityAppearanceSheet.Items), Id);
        }
    }
}
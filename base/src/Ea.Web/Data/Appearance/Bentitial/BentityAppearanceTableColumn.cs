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
using Ea.Emit;
using Ea.Meta;
using Ea.UI;
using Ea.Web.UI;
using Ea.Xml;
using System;

namespace Ea.Web.Data.Appearance.Bentitial
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BentityAppearanceTableColumn : SecondaryMetaModelWithCombIdentified
    {
        private BentityAppearanceTable parent;

        private Type viewDefaultControlType;
        private InstantiateConstructorHandler viewControlCreateHandler;

        /// <summary>
        /// 水平对齐
        /// </summary>
        [XmlIgnoreValue(TextAlign.Auto)]
        public TextAlign TextAlign { get; set; } = TextAlign.Auto;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual TextAlign GetTextAlign()
        {
            return TextAlign;
        }

        /// <summary>
        /// 指定宽度（单位为rem）
        /// </summary>
        [XmlIgnoreValue(0)]
        public int Width { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public BentityAppearanceTable Parent
        {
            get { return parent; }
            internal set
            {
                parent = value;
                SetParentMetaModel(value);
            }
        }

        #region 查看控件

        /// <summary>
        /// 指定查看控件类型
        /// </summary>
        public Type ViewControlType
        {
            get;
            set;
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
        /// <returns></returns>
        public Control CreateViewControl(IRunningContext runningContext)
        {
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
        /// 
        /// </summary>
        [XmlIgnore]
        protected Type DynamicTableColumnType
        {
            get;
            set;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InteralInitialize(IRunningContext runningContext)
        {
            Initialize(runningContext);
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
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public virtual string GetHeadText(IRunningContext runningContext)
        {
            return string.Empty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public virtual string GetContentText(IRunningContext runningContext)
        {
            return string.Empty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(BentityAppearanceTable.Columns), Id);
        }

        /// <summary>
        /// 载入动态布局（根据设置自动生成）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="table"></param>
        internal void LoadDynamicPresence(IRunningContext runningContext, bool designing, Table table)
        {
            LoadDynamicPresenceImpl(runningContext, designing, table);
        }

        /// <summary>
        /// 载入动态布局（根据设置自动生成）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="table"></param>
        protected abstract void LoadDynamicPresenceImpl(IRunningContext runningContext, bool designing, Table table);

        /// <summary>
        /// 载入动态布局（根据设置自动生成）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="table"></param>
        internal void LoadDynamicPresence(IRunningContext runningContext, bool designing, DynamicTable table)
        {
            LoadDynamicPresenceImpl(runningContext, designing, table);
        }

        /// <summary>
        /// 载入动态布局（根据设置自动生成）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="table"></param>
        protected abstract void LoadDynamicPresenceImpl(IRunningContext runningContext, bool designing, DynamicTable table);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual TableCell CreateCell(IRunningContext runningContext)
        {
            return new TableCell().SetTextAlign(GetTextAlign()).As<TableCell>();
        }
    }
}
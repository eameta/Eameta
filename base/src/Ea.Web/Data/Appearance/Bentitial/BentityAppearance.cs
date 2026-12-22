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
using Ea.Data.Expressive;
using Ea.Meta;
using Ea.Web.Appearance;
using Ea.Web.Expressive.Normal;
using Ea.Web.Mold.Entitic;
using Ea.Web.Mold.Field;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Web.UI.Presentation.Dynamic;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.Appearance.Bentitial
{
    /// <summary>
    /// 表单自身外观
    /// </summary>
    [XmlSerializable]
    [MetaModelRequires(typeof(SnippetPresence))]
    [MetaModelRequires(typeof(ResponderExtension))]
    [MetaModelRequires(typeof(Bentity))]
    [GuidAttribute("cad37403-681c-4b06-8f7f-e92eef5c5fbe")] //0374d3ca1c68064b8f7fe92eef5c5fbe
    public sealed class BentityAppearance: PrimaryMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH = $"{ApplicationAppearance.META_PATH_ROOT}{MetaUtil.PATH_SEPARATOR}Bentity";

        private BentityAppearanceTable defaultTable;
        private BentityAppearanceSheet defaultSheet;

        private BentityAppearanceBfields latestBfields;
        private Bentity bentity;



        /// <summary>
        /// 
        /// </summary>
        public BentityAppearance()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentity"></param>
        public BentityAppearance(Bentity bentity)
        {
            ArgumentValidation.CheckNull(nameof(bentity), bentity);
            EntityName = bentity.EntityName;
            this.bentity = bentity;
            IsAutoModel = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Bentity Bentity
        {
            get { return bentity; }
        }

        /// <summary>
        /// 上一次的布局字段集合（用于实现自动补充新增字段到已有布局）
        /// </summary>
        public BentityAppearanceBfields LatestBfields
        {
            get { return latestBfields ??= new BentityAppearanceBfields(this); }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                latestBfields = value;
            }
        }

        #region 默认表格外观

        /// <summary>
        /// 默认表格
        /// </summary>
        public BentityAppearanceTable DefaultTable
        {
            get => defaultTable ??= new BentityAppearanceTable() { Parent = this };
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                defaultTable = value;
            }
        }

        #endregion

        #region 默认表单外观

        /// <summary>
        /// 默认表单
        /// </summary>
        public BentityAppearanceSheet DefaultSheet
        {
            get => defaultSheet ??= new BentityAppearanceSheet() { Parent = this };
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                defaultSheet = value;
            }
        }

        #endregion

        #region 默认页面

        /// <summary>
        /// 默认新增页面
        /// </summary>
        public ResponderKey AddResponderKey
        {
            get;
            set;
        }

        /// <summary>
        /// 默认修改页面
        /// </summary>
        public ResponderKey ModifyResponderKey
        {
            get;
            set;
        }

        /// <summary>
        /// 默认列表页面
        /// </summary>
        public ResponderKey ListResponderKey
        {
            get;
            set;
        }

        /// <summary>
        /// 默认详情页面
        /// </summary>
        public ResponderKey DetailResponderKey
        {
            get;
            set;
        }

        #endregion

        #region 自定义控件

        #region 表控件

        /// <summary>
        /// 普通列表
        /// </summary>
        public SnippetPresenceKey ListTablePresenceKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public SnippetPresenceKey EnsureListTableKey(IRunningContext runningContext)
        {
            Comb id = Comb.Empty;
            if (ListTablePresenceKey != null)
            {
                id = ListTablePresenceKey.Id;
                // 确保该自定义控件已存在
                if (ListTablePresenceKey.TryGet(runningContext, out _))
                {
                    return ListTablePresenceKey;
                }
            }

            SnippetPresence listTable = CreateTableSnippetPresence<ListTableDynamicPresence>(runningContext, Bentity, id, "列表");
            ListTablePresenceKey = listTable.SnippetPresenceKey;

            runningContext.Transact(MetaUtil.CommentNew(runningContext, listTable),
                MetaUtil.CreateSetCommand(listTable),
                MetaUtil.CreateSetCommand(this));

            return ListTablePresenceKey;
        }

        /// <summary>
        /// 弹出选择列表
        /// </summary>
        public SnippetPresenceKey PopupTablePresenceKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public SnippetPresenceKey EnsurePopupTableKey(IRunningContext runningContext)
        {
            Comb id = Comb.Empty;
            if (PopupTablePresenceKey != null)
            {
                id = PopupTablePresenceKey.Id;
                // 确保该自定义控件已存在
                if (PopupTablePresenceKey.TryGet(runningContext, out _))
                {
                    return PopupTablePresenceKey;
                }
            }

            SnippetPresence popupTable = CreateTableSnippetPresence<SiciteSinglePickerPopupTableDynamicPresence>(runningContext, Bentity, id, "弹出选择");
            PopupTablePresenceKey = popupTable.SnippetPresenceKey;

            runningContext.Transact(MetaUtil.CommentNew(runningContext, popupTable),
                MetaUtil.CreateSetCommand(popupTable),
                MetaUtil.CreateSetCommand(this));

            return PopupTablePresenceKey;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <param name="id"></param>
        /// <param name="comment"></param>
        /// <returns></returns>
        private static SnippetPresence CreateTableSnippetPresence<T>(IRunningContext runningContext, Bentity bentity, Comb id, string comment) where T : AbstractBentityTableDynamicPresence
        {
            SnippetPresenceKey key = new SnippetPresenceKey(id.IsEmpty ? Comb.NewComb() : id);

            SnippetPresence snippetPresence = new SnippetPresence();
            snippetPresence.Key = key;
            snippetPresence.ModuleId = bentity.ModuleId;
            snippetPresence.RootControlType = typeof(Table);
            snippetPresence.DataResourceDeclaration = new DataResourceDeclaration();
            // 表数据集合
            snippetPresence.DataResourceDeclaration.MultiItems.Add(new DataItemResourceDeclaration()
            {
                Type = typeof(Edata),
                ItemKey = string.Empty,
                SpecKey = MetaUtil.BuildKey(bentity),
                ModelComment = bentity.GetDesigningDisplayName(runningContext)
            });
            // 字段权限
            snippetPresence.DataResourceDeclaration.Items.Add(new DataItemResourceDeclaration()
            {
                Type = typeof(BentityRuntimeAccess),
                ItemKey = string.Empty
            });
            // 批量选择
            snippetPresence.DataResourceDeclaration.Items.Add(new DataItemResourceDeclaration()
            {
                Type = typeof(BatchChoice),
                ItemKey = string.Empty
            });
            // 排序条件
            snippetPresence.DataResourceDeclaration.Items.Add(new DataItemResourceDeclaration()
            {
                Type = typeof(QueryOrders),
                ItemKey = string.Empty
            });
            snippetPresence.ModelComment = $"{bentity.GetDesigningDisplayName(runningContext)}{comment}";

            // 生成根控件并设置动态布局
            Table table = snippetPresence.CreateRoot(runningContext).As<Table>();
            table.SetDynamicPresence(runningContext.Kernel.GetTypeId<T>())
                .SetDesignTitle(snippetPresence.ModelComment);
            snippetPresence.Content.SetRoot(runningContext.Kernel, table);

            return snippetPresence;
        }

        #endregion

        #region 查询面板控件

        /// <summary>
        /// 普通查询面板控件
        /// </summary>
        public SnippetPresenceKey NormalQueryPanelPresenceKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public SnippetPresenceKey EnsureNormalQueryPanelKey(IRunningContext runningContext)
        {
            Comb id = Comb.Empty;
            if (NormalQueryPanelPresenceKey != null)
            {
                id = NormalQueryPanelPresenceKey.Id;
                // 确保该自定义控件已存在
                if (NormalQueryPanelPresenceKey.TryGet(runningContext, out _))
                {
                    return NormalQueryPanelPresenceKey;
                }
            }

            SnippetPresence queryPanel = CreateNormalQueryPanelSnippetPresence(runningContext, Bentity, id);
            NormalQueryPanelPresenceKey = queryPanel.SnippetPresenceKey;

            runningContext.Transact(MetaUtil.CommentNew(runningContext, queryPanel),
                MetaUtil.CreateSetCommand(queryPanel),
                MetaUtil.CreateSetCommand(this));

            return NormalQueryPanelPresenceKey;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        private static SnippetPresence CreateNormalQueryPanelSnippetPresence(IRunningContext runningContext, Bentity bentity, Comb id)
        {
            SnippetPresenceKey key = new SnippetPresenceKey(id.IsEmpty ? Comb.NewComb() : id);

            SnippetPresence snippetPresence = new SnippetPresence();
            snippetPresence.Key = key;
            snippetPresence.ModuleId = bentity.ModuleId;
            snippetPresence.RootControlType = typeof(NormalQueryPanel);
            snippetPresence.DataResourceDeclaration = new DataResourceDeclaration();
            // 查询条件
            snippetPresence.DataResourceDeclaration.Items.Add(new DataItemResourceDeclaration()
            {
                Type = typeof(QueryConditions),
                ItemKey = string.Empty,
                SpecKey = MetaUtil.BuildKey(bentity),
                ModelComment = bentity.GetDesigningDisplayName(runningContext)
            });
            // 排序
            snippetPresence.DataResourceDeclaration.Items.Add(new DataItemResourceDeclaration()
            {
                Type = typeof(QueryOrders),
                ItemKey = string.Empty,
                SpecKey = MetaUtil.BuildKey(bentity),
                ModelComment = bentity.GetDesigningDisplayName(runningContext)
            });
            // 字段权限
            snippetPresence.DataResourceDeclaration.Items.Add(new DataItemResourceDeclaration()
            {
                Type = typeof(BentityRuntimeAccess),
                ItemKey = string.Empty
            });
            snippetPresence.ModelComment = $"{bentity.GetDesigningDisplayName(runningContext)}{runningContext.GetString(typeof(NormalQueryPanel))}";

            // 生成根控件并设置动态布局
            NormalQueryPanel normalQueryPanel = snippetPresence.CreateRoot(runningContext).As<NormalQueryPanel>();
            normalQueryPanel.SetDynamicPresence(runningContext.Kernel.GetTypeId<NormalQueryPanelDynamicPresence>())
                .SetDesignTitle(snippetPresence.ModelComment);
            snippetPresence.Content.SetRoot(runningContext.Kernel, normalQueryPanel);

            return snippetPresence;
        }

        #endregion

        #region 表单控件

        /// <summary>
        /// 
        /// </summary>
        public SnippetPresenceKey DetailSheetPresenceKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public SnippetPresenceKey EnsureDetailSheetKey(IRunningContext runningContext)
        {
            Comb id = Comb.Empty;
            if (DetailSheetPresenceKey != null)
            {
                id = DetailSheetPresenceKey.Id;
                // 确保该自定义控件已存在
                if (DetailSheetPresenceKey.TryGet(runningContext, out Presence presence))
                {
                    // 旧表单兼容布局（根为 FormPanel）升级为 Sheet 根布局片段，旧片段原样放进新 Sheet 中
                    SnippetPresence wrapper = UpgradeCompatibleSheetPresence(runningContext, (SnippetPresence)presence, "查看");
                    if (wrapper == null)
                    {
                        return DetailSheetPresenceKey;
                    }

                    DetailSheetPresenceKey = wrapper.SnippetPresenceKey;
                    runningContext.Transact(MetaUtil.CommentNew(runningContext, wrapper),
                        MetaUtil.CreateSetCommand(wrapper),
                        MetaUtil.CreateSetCommand(this));
                    return DetailSheetPresenceKey;
                }
            }

            // 创建自定义控件
            SnippetPresence detailSheet = CreateDetailSheetSnippetPresence<EdataSheetViewDynamicPresence>(runningContext, Bentity, id, "查看");
            DetailSheetPresenceKey = detailSheet.SnippetPresenceKey;

            runningContext.Transact(MetaUtil.CommentNew(runningContext, detailSheet),
                MetaUtil.CreateSetCommand(detailSheet),
                MetaUtil.CreateSetCommand(this));

            return DetailSheetPresenceKey;
        }

        /// <summary>
        /// 将旧表单兼容布局（根为 FormPanel 的片段）升级为 Sheet 根布局片段
        /// <para>
        /// 新片段内容为 Sheet > FormPanel（引用旧片段），旧片段内容保持不变；
        /// 根不是 FormPanel 时返回 null。
        /// </para>
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sheetPresence">现有布局片段</param>
        /// <param name="comment">新片段注释后缀</param>
        /// <returns>升级后的 Sheet 根片段；无需升级时返回 null</returns>
        private SnippetPresence UpgradeCompatibleSheetPresence(IRunningContext runningContext, SnippetPresence sheetPresence, string comment)
        {
            Kernel kernel = runningContext.Kernel;
            if (sheetPresence.GetContentRootType(kernel) != typeof(FormPanel))
            {
                return null;
            }

            SnippetPresence wrapper = new SnippetPresence();
            wrapper.Key = new SnippetPresenceKey(Comb.NewComb());
            wrapper.ModuleId = sheetPresence.ModuleId;
            wrapper.RootControlType = typeof(Sheet);
            wrapper.DataResourceDeclaration = sheetPresence.DataResourceDeclaration == null
                ? CreateSheetDataResourceDeclaration(runningContext, Bentity)
                : XmlUtil.Clone(kernel, sheetPresence.DataResourceDeclaration);
            wrapper.ModelComment = string.IsNullOrEmpty(sheetPresence.ModelComment)
                ? $"{Bentity.GetDesigningDisplayName(runningContext)}{comment}"
                : sheetPresence.ModelComment;

            // 新 Sheet 作为布局根，旧的 FormPanel 兼容布局由内层 FormPanel 引用，保持原内容不变
            Sheet sheet = wrapper.CreateRoot(runningContext).As<Sheet>();
            sheet.SetDesignTitle(wrapper.ModelComment);
            FormPanel formPanel = new FormPanel();
            formPanel.SetReferencingPresence(sheetPresence.SnippetPresenceKey)
                .SetDesignTitle(wrapper.ModelComment);
            sheet.Controls.Add(formPanel);
            wrapper.Content.SetRoot(kernel, sheet);

            return wrapper;
        }

        /// <summary>
        /// 创建表单布局片段默认的数据资源声明
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <returns></returns>
        private static DataResourceDeclaration CreateSheetDataResourceDeclaration(IRunningContext runningContext, Bentity bentity)
        {
            DataResourceDeclaration declaration = new DataResourceDeclaration();
            declaration.Items.Add(new DataItemResourceDeclaration()
            {
                Type = typeof(Edata),
                ItemKey = string.Empty,
                SpecKey = MetaUtil.BuildKey(bentity),
                ModelComment = bentity.GetDesigningDisplayName(runningContext)
            });
            // 字段权限
            declaration.Items.Add(new DataItemResourceDeclaration()
            {
                Type = typeof(BentityRuntimeAccess),
                ItemKey = string.Empty
            });
            return declaration;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <param name="id"></param>
        /// <param name="comment"></param>
        /// <returns></returns>
        private static SnippetPresence CreateDetailSheetSnippetPresence<T>(IRunningContext runningContext, Bentity bentity, Comb id, string comment) where T : EdataSheetDynamicPresence
        {
            SnippetPresenceKey key = new SnippetPresenceKey(id.IsEmpty ? Comb.NewComb() : id);

            SnippetPresence snippetPresence = new SnippetPresence();
            snippetPresence.Key = key;
            snippetPresence.ModuleId = bentity.ModuleId;
            snippetPresence.RootControlType = typeof(Sheet);
            snippetPresence.DataResourceDeclaration = CreateSheetDataResourceDeclaration(runningContext, bentity);
            snippetPresence.ModelComment = $"{bentity.GetDesigningDisplayName(runningContext)}{comment}";
            // 生成根控件并设置动态布局（表单外包一层 Sheet，字段动态布局绑在其中的 FormPanel 上）
            Sheet sheet = snippetPresence.CreateRoot(runningContext).As<Sheet>();
            sheet.SetDesignTitle(snippetPresence.ModelComment);
            FormPanel formPanel = new FormPanel();
            formPanel.SetDynamicPresence(runningContext.Kernel.GetTypeId<EdataSheetViewDynamicPresence>())
                .SetDesignTitle(snippetPresence.ModelComment);
            sheet.Controls.Add(formPanel);
            snippetPresence.Content.SetRoot(runningContext.Kernel, sheet);

            return snippetPresence;
        }

        /// <summary>
        /// 
        /// </summary>
        public SnippetPresenceKey EditSheetPresenceKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public SnippetPresenceKey EnsureEditSheetKey(IRunningContext runningContext)
        {
            Comb id = Comb.Empty;
            if (EditSheetPresenceKey != null)
            {
                id = EditSheetPresenceKey.Id;
                // 确保该自定义控件已存在
                if (EditSheetPresenceKey.TryGet(runningContext, out Presence presence))
                {
                    // 旧表单兼容布局（根为 FormPanel）升级为 Sheet 根布局片段，旧片段原样放进新 Sheet 中
                    SnippetPresence wrapper = UpgradeCompatibleSheetPresence(runningContext, (SnippetPresence)presence, "编辑");
                    if (wrapper == null)
                    {
                        return EditSheetPresenceKey;
                    }

                    EditSheetPresenceKey = wrapper.SnippetPresenceKey;
                    runningContext.Transact(MetaUtil.CommentNew(runningContext, wrapper),
                        MetaUtil.CreateSetCommand(wrapper),
                        MetaUtil.CreateSetCommand(this));
                    return EditSheetPresenceKey;
                }
            }

            // 创建自定义控件
            SnippetPresence editSheet = CreateEditSheetSnippetPresence<EdataSheetEditDynamicPresence>(runningContext, Bentity, id, "编辑");
            EditSheetPresenceKey = editSheet.SnippetPresenceKey;

            runningContext.Transact(MetaUtil.CommentNew(runningContext, editSheet),
                MetaUtil.CreateSetCommand(editSheet),
                MetaUtil.CreateSetCommand(this));

            return EditSheetPresenceKey;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <param name="id"></param>
        /// <param name="comment"></param>
        /// <returns></returns>
        private static SnippetPresence CreateEditSheetSnippetPresence<T>(IRunningContext runningContext, Bentity bentity, Comb id, string comment) where T: EdataSheetDynamicPresence
        {
            SnippetPresenceKey key = new SnippetPresenceKey(id.IsEmpty ? Comb.NewComb() : id);

            SnippetPresence snippetPresence = new SnippetPresence();
            snippetPresence.Key = key;
            snippetPresence.ModuleId = bentity.ModuleId;
            snippetPresence.RootControlType = typeof(Sheet);
            snippetPresence.DataResourceDeclaration = CreateSheetDataResourceDeclaration(runningContext, bentity);
            snippetPresence.ModelComment = $"{bentity.GetDesigningDisplayName(runningContext)}{comment}";
            // 生成根控件并设置动态布局（表单外包一层 Sheet，字段动态布局绑在其中的 FormPanel 上）
            Sheet sheet = snippetPresence.CreateRoot(runningContext).As<Sheet>();
            sheet.SetDesignTitle(snippetPresence.ModelComment);
            FormPanel formPanel = new FormPanel();
            formPanel.SetDynamicPresence(runningContext.Kernel.GetTypeId<EdataSheetEditDynamicPresence>())
                .SetDesignTitle(snippetPresence.ModelComment);
            sheet.Controls.Add(formPanel);
            snippetPresence.Content.SetRoot(runningContext.Kernel, sheet);

            return snippetPresence;
        }

        #endregion

        #endregion

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InternalInitialize(IRunningContext runningContext)
        {
            bentity = runningContext.Service<IBentityService>().Get(EntityName);

            DefaultTable.InternalInitialize(runningContext);
            DefaultSheet.InternalInitialize(runningContext);

            if (ListResponderKey.IsEmpty)
            {
                ListResponderKey = GetDefaultResponderKey<List>(runningContext);
            }
            if (AddResponderKey.IsEmpty)
            {
                AddResponderKey = GetDefaultResponderKey<Add>(runningContext);
            }
            if (DetailResponderKey.IsEmpty)
            {
                DetailResponderKey = GetDefaultResponderKey<Detail>(runningContext);
            }
            if (ModifyResponderKey.IsEmpty)
            {
                ModifyResponderKey = GetDefaultResponderKey<Modify>(runningContext);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        private ResponderKey GetDefaultResponderKey<T>(IRunningContext runningContext) where T: AbstractPageControl
        {
            foreach (Responder responder in ResponderMold.GetManager(runningContext.Kernel).Get(typeof(T)).GetResponders(runningContext))
            {
                IEntityResponderExtension responderExtension = (IEntityResponderExtension)responder.GetExtension(runningContext);
                if (responderExtension.EntityName == EntityName)
                {
                    return responder.Key;
                }
            }
            return ResponderKey.Empty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            InternalInitialize(runningContext);
        }

        #endregion

        #region 元模型方法

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH, EntityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParsePrimaryDependantLevel(IRunningContext runningContext, IMetaModel targetModel)
        {
            (MetaModelDependentLevel level, IMetaModel model) = base.ParsePrimaryDependantLevel(runningContext, targetModel);

            if (level == MetaModelDependentLevel.Strong)
            {
                return (level, model);
            }

            if (targetModel is Bentity _bentity && _bentity.EntityName == EntityName)
            {
                return (MaxDependentLevel(level, MetaModelDependentLevel.Strong), this);
            }

            if (targetModel is ResponderExtension targetResponderExtension)
            {
                ResponderKey targetResponderKey = targetResponderExtension.Responder.Key;
                if (targetResponderKey == AddResponderKey
                    || targetResponderKey == DetailResponderKey
                    || targetResponderKey == ModifyResponderKey
                    || targetResponderKey == ListResponderKey)
                {
                    return (MaxDependentLevel(level, MetaModelDependentLevel.Breakable), this);
                }

                return (MetaModelDependentLevel.None, this);
            }

            if (targetModel is SnippetPresence snippetPresence)
            {
                SnippetPresenceKey targetSnippetPresenceKey = snippetPresence.SnippetPresenceKey;

                // 依赖由引用该自定义控件的下级项持有
                BentityAppearanceSheetItem sheetItem = GetReferencingSheetItem(defaultSheet, targetSnippetPresenceKey);
                if (sheetItem != null)
                {
                    return (MaxDependentLevel(level, MetaModelDependentLevel.Breakable), sheetItem);
                }

                BentityAppearanceTableBfieldColumn tableColumn = GetReferencingTableColumn(defaultTable, targetSnippetPresenceKey);
                if (tableColumn != null)
                {
                    return (MaxDependentLevel(level, MetaModelDependentLevel.Breakable), tableColumn);
                }

                if (ListTablePresenceKey == targetSnippetPresenceKey
                    || PopupTablePresenceKey == targetSnippetPresenceKey
                    || NormalQueryPanelPresenceKey == targetSnippetPresenceKey
                    || DetailSheetPresenceKey == targetSnippetPresenceKey
                    || EditSheetPresenceKey == targetSnippetPresenceKey)
                {
                    return (MaxDependentLevel(level, MetaModelDependentLevel.Breakable), this);
                }
            }

            return (MetaModelDependentLevel.None, this);
        }

        /// <summary>
        /// 获取表单外观的下级项中引用指定自定义控件的项
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="snippetPresenceKey"></param>
        /// <returns></returns>
        private static BentityAppearanceSheetItem GetReferencingSheetItem(BentityAppearanceSheet sheet, SnippetPresenceKey snippetPresenceKey)
        {
            if (sheet == null)
            {
                return null;
            }

            foreach (BentityAppearanceSheetItem item in sheet.Items)
            {
                if (item.ViewPresenceKey == snippetPresenceKey || item.EditPresenceKey == snippetPresenceKey)
                {
                    return item;
                }
            }

            return null;
        }

        /// <summary>
        /// 获取表格外观的下级列中引用指定自定义控件的列
        /// </summary>
        /// <param name="table"></param>
        /// <param name="snippetPresenceKey"></param>
        /// <returns></returns>
        private static BentityAppearanceTableBfieldColumn GetReferencingTableColumn(BentityAppearanceTable table, SnippetPresenceKey snippetPresenceKey)
        {
            if (table == null)
            {
                return null;
            }

            foreach (BentityAppearanceTableColumn column in table.Columns)
            {
                if (column is BentityAppearanceTableBfieldColumn bfieldColumn && bfieldColumn.ViewPresenceKey == snippetPresenceKey)
                {
                    return bfieldColumn;
                }
            }

            return null;
        }

        #endregion
    }
}

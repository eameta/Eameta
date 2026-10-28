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

using Ea.Xml;
using System;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractTreeControl : AbstractHtmlContainerElementControl, IRepeatableControl, IDataControl, INamingContainer
    {
        private Action<IRunningContext, ControlCollection, int> cloningHandler;
        private int latestPostBackGroupCount = Int32.MinValue;
        private int resumeGroupCount;
        private int currentGroupCount;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractTreeControl(HtmlTag htmlTag)
            : base(htmlTag, DataResourceCreatingType.InheritClearMulti)
        {
        }

        #region 数据资源及上下文

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Type actualNodeDataType = ActualNodeDataType;
            ITree root = (ITree)current.Get(actualNodeDataType, DataName);
            current.SetMulti<ITree>(string.Empty, new TreeDepthFirstEnumerator<ITree>(root));
            if (actualNodeDataType == typeof(EdataTree))
            {
                current.SetMulti<Edata>(string.Empty, new TreeValueDepthFirstEnumerator<Edata>((EdataTree)root));
            }
            else if (actualNodeDataType != typeof(ITree))
            {
                current.SetMulti(actualNodeDataType, string.Empty, new TreeDepthFirstEnumerator<ITree>(root));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<ITree>();
            Type actualNodeDataType = ActualNodeDataType;
            if (actualNodeDataType == typeof(EdataTree))
            {
                current.MultiItems.Add<Edata>().AddSpec(typeof(Bentity), parent.Items.Get<EdataTree>(DataName).GetSpec<Bentity>());
            }
            else if (actualNodeDataType != typeof(ITree))
            {
                current.MultiItems.Add(actualNodeDataType);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="itemKey"></param>
        /// <returns></returns>
        protected override Comb EnsureDataResourceId(Type dataType, string itemKey)
        {
            // 因为TreeView会把一个树形数据深度优先遍历，
            // 从而获得由所有树形数据节点组成的集合，
            // 再将集合以多项型数据的方式插入到数据上下文。
            if (ActualNodeDataType == dataType && String.IsNullOrEmpty(itemKey))
            {
                if (Parent != null)
                {
                    return Parent.TraceBackDataResourceId(dataType, itemKey);
                }
            }
            return base.EnsureDataResourceId(dataType, itemKey);
        }

        #endregion

        /// <summary>
        /// 树节点数据类型，必须是实现了 <see cref="ITree"/> 接口的数据类型
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(Type), Data1 = typeof(ITree), Data2 = typeof(TreeDataTypePredict))]
        public Type TreeDataType
        {
            get;
            set;
        }

        /// <summary>
        /// 树节点类型
        /// </summary>
        private Type ActualNodeDataType
        {
            get { return TreeDataType ?? typeof(ITree); }
        }

        /// <summary>
        /// 数据名称
        /// </summary>
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 是否忽略根节点
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool IgnoreRoot
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 初始展开层级
        /// </summary>
        public Expression InitialOpenLevel
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected int GetInitialOpenLevel()
        {
            if (Expression.IsNullOrEmpty(InitialOpenLevel))
            {
                return 0;
            }

            return InitialOpenLevel.Evaluate<int>(RunningContext, CreateExpressionContext());
        }

        /// <summary>
        /// 可切换开合
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool Toggleable
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        public event Action<ControlCollection, int> ItemGroupCreate;

        /// <summary>
        /// 获取最近一次回发的分组数据组数量
        /// </summary>
        /// <returns></returns>
        internal int GetLatestPostBackGroupCount()
        {
            if (latestPostBackGroupCount >= 0)
            {
                return latestPostBackGroupCount;
            }

            try
            {
                latestPostBackGroupCount = Request.Form.Get<int>(UniqueId);
            }
            catch
            {
                latestPostBackGroupCount = 0;
            }
            return latestPostBackGroupCount;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            SetChildControlsCreated();

            /*
             * 注意：创建下级控件的动作必须放在数据绑定时。
             * 因为创建下级控件时可能会有数据绑定动作，或者注册数据绑定事件。
             * 如果在PreRender时创建下级控件，则会因为数据绑定早已调用而导致下级控件的数据绑定失效。
             */
            ITree tree = (ITree)DataContext.Get(ActualNodeDataType, DataName);
            currentGroupCount = TreeUtil.Count(tree);
            if (currentGroupCount != resumeGroupCount)
            {
                Controls.Clear();
            }
            else
            {
                return;
            }

            if (currentGroupCount <= 0)
            {
                return;
            }

            for (int groupIndex = 0; groupIndex < currentGroupCount; groupIndex++)
            {
                CreateItemGroup(groupIndex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            base.CreateChildControls();

            if (!IsPostBack)
            {
                return;
            }

            currentGroupCount = resumeGroupCount = GetLatestPostBackGroupCount();
            for (int groupIndex = 0; groupIndex < resumeGroupCount; groupIndex++)
            {
                CreateItemGroup(groupIndex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupIndex"></param>
        private void CreateItemGroup(int groupIndex)
        {
            if (ItemGroupCreate != null)
            {
                ItemGroupCreate(Controls, groupIndex);
            }
            if (cloningHandler != null)
            {
                cloningHandler(RunningContext, Controls, groupIndex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            base.Render(writer);
            if (IsRunningControl)
            {
                writer.RenderInputHidden(UniqueId, Plain.Serialize(currentGroupCount));
            }
        }

        #region IRepeatableControl成员

        /// <summary>
        /// 
        /// </summary>
        bool IRepeatableControl.IsRepeatableControl
        {
            get { return true; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="handler"></param>
        void IRepeatableControl.RegisterCloningHandler(string propertyName, Action<IRunningContext, ControlCollection, int> handler)
        {
            cloningHandler = handler;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        void IRepeatableControl.SetCloningHandlers(IRepeatableControl target)
        {
            target.RegisterCloningHandler(nameof(Controls), cloningHandler);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            // 预收集时不处理
            if (!prodromal)
            {
                base.CollectControl(prodromal);
            }
        }

        /// <summary>
        /// 树形数据类型
        /// </summary>
        private sealed class TreeDataTypePredict : IPredictObjectWithDataResource
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="dataResource"></param>
            /// <param name="data"></param>
            /// <returns></returns>
            bool IPredictObjectWithDataResource.Predict(DataResource dataResource, object data)
            {
                var enumerator = dataResource.Items.GetRecursiveEnumerator();
                while (enumerator.MoveNext())
                {
                    var item = enumerator.Current;
                    if (item.Type.IsAssignableFrom((Type)data))
                    {
                        return true;
                    }
                }
                return false;
            }
        }
    }
}
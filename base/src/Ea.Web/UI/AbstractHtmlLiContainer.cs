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
using Ea.Web.UI.Presentation;
using Ea.Xml;
using System;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractHtmlLiContainer : AbstractHtmlContainerElementControl, IRepeatableControl, IRepeatableAdvancedControl, INamingContainer
    {
        private Action<IRunningContext, ControlCollection> beforeHandler;
        private Action<IRunningContext, ControlCollection, int> cloningHandler;
        private Action<IRunningContext, ControlCollection> afterHandler;

        private int latestPostBackGroupCount = -1;
        private int resumeGroupCount = -1;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        protected AbstractHtmlLiContainer(HtmlTag tag) : base(tag)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        /// <param name="dataResourceCreatingType"></param>
        protected AbstractHtmlLiContainer(HtmlTag tag, DataResourceCreatingType dataResourceCreatingType) : base(tag, dataResourceCreatingType)
        {
        }

        /// <summary>
        /// 是否重复式控件
        /// </summary>
        public bool IsRepeatable
        {
            get;
            set;
        }

        /// <summary>
        /// 创建重复项前事件（包括项容器控件）
        /// </summary>
        public event Action<ControlCollection> BeforeItemGroupCreating;

        /// <summary>
        /// 重复项创建事件（包括创建重复项容器控件）
        /// </summary>
        public event Action<ControlCollection, int> ItemGroupCreate;

        /// <summary>
        /// 创建重复项后事件（包括项容器控件）
        /// </summary>
        public event Action<ControlCollection> AfterItemGroupCreated;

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
        /// 获取组数量（由上下文绑定获得）
        /// </summary>
        internal int GroupCount
        {
            get;
            private set;
        }

        /// <summary>
        /// 启用活动切换（客户端脚本切换活动项）
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue(false)]
        public bool ActiveToggleEnable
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

            SetChildControlsCreated();

            /*
             * 注意：创建下级控件的动作必须放在数据绑定时。
             * 因为创建下级控件时可能会有数据绑定动作，或者注册数据绑定事件。
             * 如果在PreRender时创建下级控件，则会因为数据绑定早已调用而导致下级控件的数据绑定失效。
             */
            if (IsRepeatable)
            {
                GroupCount = Math.Max(0, DataContext.CountMulti());

                int offset, count;

                // 发生过回发恢复
                if (resumeGroupCount >= 0)
                {
                    if (AfterItemGroupCreated != null)
                    {
                        // 实际绑定数量不等于回发数量，清理后重新创建
                        if (GroupCount != resumeGroupCount)
                        {
                            Controls.Clear();
                            offset = 0;
                            count = GroupCount;
                            beforeHandler?.Invoke(RunningContext, Controls);
                            BeforeItemGroupCreating?.Invoke(Controls);
                            CreateItemGroups(offset, count);
                            AfterItemGroupCreated?.Invoke(Controls);
                            afterHandler?.Invoke(RunningContext, Controls);
                        }
                    }
                    else
                    {
                        if (GroupCount < resumeGroupCount)
                        {
                            // 实际绑定数量小于回发数量，清除所有控件后重新创建，这是因为没有办法准确删除多出的控件
                            Controls.Clear();
                            offset = 0;
                            count = GroupCount;
                            beforeHandler?.Invoke(RunningContext, Controls);
                            BeforeItemGroupCreating?.Invoke(Controls);
                            CreateItemGroups(offset, count);
                            afterHandler?.Invoke(RunningContext, Controls);
                        }
                        else
                        {
                            // 实际绑定数量大于等于回发数量，只需补创建多出的控件即可
                            offset = resumeGroupCount;
                            count = GroupCount - resumeGroupCount;
                            beforeHandler?.Invoke(RunningContext, Controls);
                            CreateItemGroups(offset, count);
                            afterHandler?.Invoke(RunningContext, Controls);
                        }
                    }
                }
                else
                {
                    // 没有发生过回发恢复，直接按照绑定数据量创建即可
                    offset = 0;
                    count = GroupCount;
                    // 触发创建前动作
                    beforeHandler?.Invoke(RunningContext, Controls);
                    BeforeItemGroupCreating?.Invoke(Controls);
                    CreateItemGroups(offset, count);
                    AfterItemGroupCreated?.Invoke(Controls);
                    afterHandler?.Invoke(RunningContext, Controls);
                }
            }

            if (ActiveToggleEnable)
            {
                SetIsShowClientId(true);
                Script.RegisterAfterJs(new JavascriptBuilder().JQuery(this).Append(".listActive();"));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="offset"></param>
        /// <param name="count"></param>
        private void CreateItemGroups(int offset, int count)
        {
            if (count > 0)
            {
                for (int i = 0; i < count; i++)
                {
                    CreateItemGroup(offset + i);
                }
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            base.Render(writer);
            
            if (!IsDesigningControl && IsRepeatable)
            {
                writer.RenderInputHidden(UniqueId, Plain.Serialize(GroupCount));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void CreateChildControls()
        {
            base.CreateChildControls();

            if (IsRepeatable && IsPostBack)
            {
                beforeHandler?.Invoke(RunningContext, Controls);
                BeforeItemGroupCreating?.Invoke(Controls);
                resumeGroupCount = GetLatestPostBackGroupCount();
                for (int groupIndex = 0; groupIndex < resumeGroupCount; groupIndex++)
                {
                    CreateItemGroup(groupIndex);
                }
                AfterItemGroupCreated?.Invoke(Controls);
                afterHandler?.Invoke(RunningContext, Controls);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupIndex"></param>
        private void CreateItemGroup(int groupIndex)
        {
            ItemGroupCreate?.Invoke(Controls, groupIndex);
            cloningHandler?.Invoke(RunningContext, Controls, groupIndex);
        }

        #region IRepeatableControl 成员

        /// <summary>
        /// 
        /// </summary>
        bool IRepeatableControl.IsRepeatableControl
        {
            get { return IsRepeatable; }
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
            target.RegisterCloningHandler(nameof(Control.Controls), cloningHandler);
            if (target is IRepeatableAdvancedControl advancedTarget)
            {
                advancedTarget.SetBeforeAfterAction(beforeHandler, afterHandler);
            }
        }

        #endregion

        #region IRepeatableAdvancedControl 成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="beforeHandler"></param>
        /// <param name="afterHandler"></param>
        void IRepeatableAdvancedControl.SetBeforeAfterAction(Action<IRunningContext, ControlCollection> beforeHandler, Action<IRunningContext, ControlCollection> afterHandler)
        {
            this.beforeHandler = beforeHandler;
            this.afterHandler = afterHandler;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            if (DataResource.MultiItems.Count > 0)
            {
                IsRepeatable = true;
            }
        }
    }
}
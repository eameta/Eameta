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
using System.Runtime.InteropServices;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Repeatable)]
    [Children(typeof(RepeaterItem), false, Repeatable = true)]
    [GuidAttribute("bdd77403-2071-402a-8dd3-17b5186f5cc9")] //0374d7bd71202a408dd317b5186f5cc9
    public sealed class Repeater : Control, IRepeatableControl, INamingContainer
    {
        private Action<IRunningContext, ControlCollection, int> cloningHandler;
        private int latestPostBackGroupCount = Int32.MinValue;
        private int resumeGroupCount;
        private int currentGroupCount;

        /// <summary>
        /// 
        /// </summary>
        public event Action<ControlCollection, int> ItemGroupCreate;

        /// <summary>
        /// 呈现器
        /// </summary>
        [XmlIgnore]
        public RepeaterRenderer Renderer
        {
            get;
            set;
        }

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
        private void DataBindedCreateChildControls()
        {
            SetChildControlsCreated();

            currentGroupCount = DataContext.CountMulti();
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
        protected internal override void PreRender()
        {
            base.PreRender();
            DataBindedCreateChildControls();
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
            if (Renderer != null)
            {
                Renderer.InternalRender(this, writer);
            }
            else
            {
                base.Render(writer);
            }
            if (IsRunningControl)
            {
                writer.RenderInputHidden(UniqueId, Plain.Serialize(currentGroupCount));
            }
        }

        #region IRepeatableControl 成员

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
    }
}
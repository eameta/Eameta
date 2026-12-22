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
using System.Text;
using Ea.Xml;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 供重复式控件使用的克隆器（运行时反序列化时使用）
    /// </summary>
    sealed class RepeatableControlsCloning
    {
        private readonly Func<IRunningContext, Control, Control> cloneControl;
        readonly List<Control> befores;
        private readonly List<Control> sources;
        readonly List<Control> afters;
        private readonly Dictionary<Control, List<Control>> beforesByOwner = new Dictionary<Control, List<Control>>(ReferenceEqualityComparer.Instance);
        private readonly Dictionary<Control, List<Control>> aftersByOwner = new Dictionary<Control, List<Control>>(ReferenceEqualityComparer.Instance);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="presence"></param>
        /// <param name="controls"></param>
        internal RepeatableControlsCloning(Presence presence, IEnumerable<Control> controls)
            : this(controls, (runningContext, source) => CloneControl(runningContext, presence, source))
        {
        }

        /// <summary>
        /// 供测试注入控件克隆委托
        /// </summary>
        /// <param name="controls"></param>
        /// <param name="cloneControl"></param>
        internal RepeatableControlsCloning(IEnumerable<Control> controls, Func<IRunningContext, Control, Control> cloneControl)
        {
            this.cloneControl = cloneControl ?? throw new ArgumentNullException(nameof(cloneControl));

            befores = new List<Control>();
            bool isBefore = true;
            sources = new List<Control>();
            afters = new List<Control>();

            foreach (Control control in controls)
            {
                if (control is ISwitchRepeatableMember srm)
                {
                    if (srm.IsRepeatable)
                    {
                        sources.Add(control);
                        isBefore = false;
                    }
                    else
                    {
                        if (isBefore)
                        {
                            befores.Add(control);
                        }
                        else
                        {
                            afters.Add(control);
                        }
                    }
                }
                else
                {
                    sources.Add(control);
                }
            }
        }

        /// <summary>
        /// 采用Xml方式克隆单个控件（保留声明布局与嵌套重复控件处理器）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="presence"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        private static Control CloneControl(IRunningContext runningContext, Presence presence, Control source)
        {
            Kernel kernel = runningContext.Kernel;
            XmlCloner xmlCloner = new XmlCloner(XmlClass.GetPool(kernel), new ControlCloningListener(runningContext, presence));
            return (Control)xmlCloner.Clone(kernel, source);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="controls"></param>
        internal void Before(IRunningContext runningContext, ControlCollection controls)
        {
            AddOwnerControls(runningContext, controls, befores, beforesByOwner, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="controls"></param>
        /// <param name="groupIndex"></param>
        internal void Clone(IRunningContext runningContext, ControlCollection controls, int groupIndex)
        {
            foreach(Control source in sources)
            {
                Control target = cloneControl(runningContext, source);
                ((IDataContextFlattenControl) target).SetIndex(groupIndex);
                //target.Recursive(delegate(Control control) { control.DeclearingPresence = presence; });
                controls.Add(target);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="controls"></param>
        internal void After(IRunningContext runningContext, ControlCollection controls)
        {
            AddOwnerControls(runningContext, controls, afters, aftersByOwner, false);
        }

        /// <summary>
        /// 按重复容器实例（controls.Owner）缓存并添加前后不可重复成员；
        /// 不同克隆实例各自持有独立副本，同一实例多次触发时复用同一批副本。
        /// 位于前的成员必须保持在控件集合开头，位于后的成员必须保持在控件集合末尾，
        /// 否则重复触发前后动作（如回发后 CreateChildControls 与 PreRender 各触发一次）
        /// 会因 ControlCollection.Add 把已存在控件移动到末尾而导致顺序颠倒。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="controls"></param>
        /// <param name="templates"></param>
        /// <param name="controlsByOwner"></param>
        /// <param name="atStart"></param>
        private void AddOwnerControls(IRunningContext runningContext, ControlCollection controls, List<Control> templates, Dictionary<Control, List<Control>> controlsByOwner, bool atStart)
        {
            if (templates.Count == 0)
            {
                return;
            }

            Control owner = controls.Owner;
            if (!controlsByOwner.TryGetValue(owner, out List<Control> ownerControls))
            {
                ownerControls = new List<Control>(templates.Count);
                foreach (Control template in templates)
                {
                    ownerControls.Add(cloneControl(runningContext, template));
                }
                controlsByOwner.Add(owner, ownerControls);
            }

            if (IsAtBoundary(controls, ownerControls, atStart))
            {
                return;
            }

            // 先摘除已有实例，再按目标位置重新加入，避免 Add 自动把已有控件移到末尾
            foreach (Control control in ownerControls)
            {
                if (controls.Contains(control))
                {
                    controls.Remove(control);
                }
            }

            if (atStart)
            {
                for (int i = ownerControls.Count - 1; i >= 0; i--)
                {
                    controls.Insert(0, ownerControls[i]);
                }
            }
            else
            {
                foreach (Control control in ownerControls)
                {
                    controls.Add(control);
                }
            }
        }

        /// <summary>
        /// 判断前后成员是否已经位于控件集合的指定边界
        /// </summary>
        /// <param name="controls"></param>
        /// <param name="ownerControls"></param>
        /// <param name="atStart"></param>
        /// <returns></returns>
        private static bool IsAtBoundary(ControlCollection controls, List<Control> ownerControls, bool atStart)
        {
            if (controls.Count < ownerControls.Count)
            {
                return false;
            }

            int offset = atStart ? 0 : controls.Count - ownerControls.Count;
            for (int i = 0; i < ownerControls.Count; i++)
            {
                if (!ReferenceEquals(controls[offset + i], ownerControls[i]))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class ControlCloningListener : AbstractXmlCloningListener
        {
            private readonly IRunningContext runningContext;
            private readonly Presence presence;

            public ControlCloningListener(IRunningContext runningContext, Presence presence)
            {
                this.runningContext = runningContext;
                this.presence = presence;
            }

            /// <summary>
            /// 
            /// </summary>
            public override bool IsInvokeCloned
            {
                get { return true; }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="cloner"></param>
            /// <param name="source"></param>
            /// <param name="target"></param>
            public override void Cloned(Kernel kernel, XmlCloner cloner, object source, object target)
            {
                Control targetControl = target as Control;
                if (targetControl == null)
                {
                    return;
                }

                targetControl.DeclearingPresence = presence;

                // 如果被克隆的控件是重复式控件，则需要特殊处理
                IRepeatableControl repeatableTarget = target as IRepeatableControl;
                if (repeatableTarget != null)
                {
                    ((IRepeatableControl) source).SetCloningHandlers(repeatableTarget);
                }
            }
        }
    }
}

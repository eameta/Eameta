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
        private readonly Presence presence;
        readonly List<Control> befores;
        private readonly List<Control> sources;
        readonly List<Control> afters;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="presence"></param>
        /// <param name="controls"></param>
        internal RepeatableControlsCloning(Presence presence, IEnumerable<Control> controls)
        {
            this.presence = presence;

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
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="controls"></param>
        internal void Before(IRunningContext runningContext, ControlCollection controls)
        {
            foreach(Control control in befores)
            {
                controls.Add(control);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="controls"></param>
        /// <param name="groupIndex"></param>
        internal void Clone(IRunningContext runningContext, ControlCollection controls, int groupIndex)
        {
            Kernel kernel = runningContext.Kernel;
            XmlCloner xmlCloner = new XmlCloner(XmlClass.GetPool(kernel), new ControlCloningListener(runningContext, presence));
            foreach(Control source in sources)
            {
                Control target = (Control)xmlCloner.Clone(kernel, source);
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
            foreach (Control control in afters)
            {
                controls.Add(control);
            }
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

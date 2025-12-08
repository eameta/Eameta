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
        private readonly List<Control> sources;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="presence"></param>
        /// <param name="sources"></param>
        internal RepeatableControlsCloning(Presence presence, IEnumerable<Control> sources)
        {
            this.presence = presence;
            this.sources = new List<Control>(sources);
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

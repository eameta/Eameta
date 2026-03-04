using Ea.Data;
using Ea.Data.Expressive;
using Ea.Web.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PropertyJoinSequenceView<T>: AbstractPropertyControl<T, JoinSequence>, INamingContainer
    {
        readonly JoinSequenceView view;

        /// <summary>
        /// 
        /// </summary>
        public PropertyJoinSequenceView()
        {
            view = new JoinSequenceView();
            Controls.Append(view);
        }

        /// <summary>
        /// 
        /// </summary>
        public bool EndEntityIsShow
        {
            get => view.EndEntityIsShow;
            set => view.EndEntityIsShow = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <param name="value"></param>
        protected override void PreRender(T target, JoinSequence value)
        {
            base.PreRender(target, value);
            view.Value = value;
        }
    }
}

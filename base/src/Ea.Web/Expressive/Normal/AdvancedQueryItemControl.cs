using Ea.Authorization;
using Ea.Data.Expressive;
using Ea.Data.Expressive.Normal;
using Ea.Expressive;
using Ea.Net;
using Ea.Web.Expressive.Patterned;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Ea.Web.Expressive.Normal
{
    /// <summary>
    /// 高级查询项控件，用于在查询面板中进行高级条件查询
    /// </summary>
    [Childfree]
    [XmlSerializable]
    [GuidAttribute("457b9d03-8a5e-4d15-b997-c7a096043ede")] //039d7b455e8a154db997c7a096043ede
    [ControlTag(ControlTag.Query)]
    public sealed class AdvancedQueryItemControl: AbstractQueryItemControl
    {
        readonly PatternedQueryPanel patternedQueryPanel;

        /// <summary>
        /// 
        /// </summary>
        public AdvancedQueryItemControl()
        {
            Body.Add(patternedQueryPanel = new PatternedQueryPanel());
            patternedQueryPanel.LabelIsShow = false;
        }

        /// <summary>
        /// 仅允许管理员
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool OnlyAdministrators
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (OnlyAdministrators && !Principal.Current.IsInRole(SystemRoles.Administrators))
            {
                Visible = false;
                return;
            }

            // 查找有Edata多数据项的控件
            Control target = Closest<Control>(control => control.DataResource.MultiItems.Contains<Edata>());
            if (target == null)
            {
                Visible = false;
                return;
            }

            if (Label.Count == 0 && LabelText == null)
            {
                LabelText = GetString(UsualText.AdvancedQuery);
            }

            patternedQueryPanel.EditExpressionResource = target.CreateQueryExpressionResourceByMulti<Edata>(RunningContext, String.Empty, String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRenderOnDesigning()
        {
            base.PreRenderOnDesigning();

            if (Label.Count == 0 && LabelText == null)
            {
                LabelText = GetString(UsualText.AdvancedQuery);
            }
        }
    }
}

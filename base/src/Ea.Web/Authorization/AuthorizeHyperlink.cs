using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authorization;
using Ea.Data;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Other))]
    [Children]
    [XmlSerializable]
    [GuidAttribute("b08f9703-9c22-4bff-a1a5-16d7d66ab8e6")] //03978fb0229cff4ba1a516d7d66ab8e6
    public sealed class AuthorizeHyperlink: AbstractHtmlA
    {
        /// <summary>
        /// 
        /// </summary>
        protected override void PreRendering()
        {
            base.PreRendering();

            Edata roleData = DataContext.Get<Edata>();
            DataKey roleKey = roleData.DataKey;
            SetResponder<Authorize>();
            AddParameter(Authorize.PARAM_ROLE, roleKey);

            AddCss(BtnCssName.Btn, BtnCssName.BtnInline);

            if (Service<IRightService>().GetRoleRight(RunningContext, roleKey).IsEmpty)
            {
                AddCss(BtnCssName.BtnOutlineSecondary);
                SetContent("新增授权");
            }
            else
            {
                AddCss(BtnCssName.BtnOutlinePrimary);
                SetContent("修改授权");
            }
        }
    }
}

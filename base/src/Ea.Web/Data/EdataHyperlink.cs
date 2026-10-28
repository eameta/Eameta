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

using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data
{
    /// <summary>
    /// Edata链接（链接到Edata数据页面）
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.General))]
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.A)]
    [GuidAttribute("8f056d03-aee3-4cad-a8f5-fdf66fe40e5d")] //036d058fe3aead4ca8f5fdf66fe40e5d
    public sealed class EdataHyperlink : AbstractEdataHyperlink
    {
        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(Data1 = typeof(ResponderFilter))]
        public override ResponderKey ResponderKey
        {
            get { return base.ResponderKey; }
            set { base.ResponderKey = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRendering()
        {
            base.PreRendering();

            if (!Visible || ResponderKey.IsEmpty)
            {
                return;
            }

            Edata data = GetEdata(DataContext);
            Responder responder = Responder.Get(RunningContext, ResponderKey);

            // 此处应考虑数据范围权限

            ((IEdataLocalizer) responder.GetExtension(RunningContext)).AddParametersTo(RunningContext, data.DataKey, Parameters);
        }

        #region 设计时加入新控件后初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void SetContent(IRunningContext runningContext)
        {
            base.SetContent(runningContext);
            if (!ResponderKey.IsEmpty)
            {
                Responder responder = Responder.Get(RunningContext, ResponderKey);
                SetContent(responder.GetPageTitle(runningContext));
            }
        }

        #endregion

        #region 内嵌类 - 响应者过滤

        /// <summary>
        /// 
        /// </summary>
        private sealed class ResponderFilter: IResponderFilter
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="mold"></param>
            /// <returns></returns>
            public bool Filter(Kernel kernel, ResponderMold mold)
            {
                return typeof (IEdataLocalizer).IsAssignableFrom(mold.ExtensionType);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="control"></param>
            /// <param name="responder"></param>
            /// <returns></returns>
            public bool Filter(IRunningContext runningContext, Control control, Responder responder)
            {
                string entityName = control.As<EdataHyperlink>().EntityName;
                IEntityResponderExtension extension = responder.GetExtension(runningContext) as IEntityResponderExtension;
                return extension != null && extension.EntityName == entityName;
            }
        }

        #endregion
    }
}
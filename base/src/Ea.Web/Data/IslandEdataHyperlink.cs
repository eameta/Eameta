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
using Ea.Data.Operational;
using Ea.Web.Configuration;
using Ea.Web.Mold.Entitic;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data
{
    /// <summary>
    /// 数据岛式单数据链接（链接到数据岛式单数据页<see cref="Mold.Entitic.IslandEdata"/>）
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Island))]
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.A)]
    [GuidAttribute("ed608a03-6d95-4d02-939f-1eea4bb4c635")] //038a60ed956d024d939f1eea4bb4c635
    public sealed class IslandEdataHyperlink : AbstractHtmlA, IEntityControl, IEdataControl
    {
        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 数据项名
        /// </summary>
        [PropertyDesigner]
        [XmlIgnoreValue("")]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string JoinPrefix
        {
            get;
            set;
        }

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
        /// <param name="dataContext"></param>
        /// <returns></returns>
        private Edata GetEdata(DataContext dataContext)
        {
            return dataContext.Get<Edata>(DataName);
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
            //Responder responder = Responder.Get(RunningContext, ResponderKey);
            BentityOperation operation = DataResource.Items.Get<Edata>(DataName).GetSpec<BentityOperation>();

            AddParameter(WebConfiguration.GetCurrent(Kernel).DataIslandParamName, DataIsland.Id)
                .AddParameter(IslandEdata.PARAM_ID, data.Id)
                .AddParameter(IslandEdata.PARAM_OPERATION, operation.Id);
        }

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
                return mold.Type == typeof(Mold.Entitic.IslandEdata);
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
                string entityName = control.As<IslandEdataHyperlink>().EntityName;
                IEntityResponderExtension extension = responder.GetExtension(runningContext) as IEntityResponderExtension;
                return extension != null && extension.EntityName == entityName;
            }
        }

        #endregion
    }
}
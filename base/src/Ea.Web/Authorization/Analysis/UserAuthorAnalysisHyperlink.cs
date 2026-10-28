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
using Ea.Web.Authorization.Analysis.ByUser;
using Ea.Web.Data;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Web.Authorization.Analysis
{
    /// <summary>
    /// 
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.Other))]
    [Children]
    [XmlSerializable]
    [GuidAttribute("9d307603-c30c-43ec-929c-de8c974ea794")] //0376309d0cc3ec43929cde8c974ea794
    public sealed class UserAuthorAnalysisHyperlink : AbstractHtmlA, IEntityControl, IDataControl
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
        /// 
        /// </summary>
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override ResponderKey ResponderKey { get => base.ResponderKey; set => base.ResponderKey = value; }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRendering()
        {
            base.PreRendering();

            if (!Visible)
            {
                return;
            }

            Edata data = DataContext.Get<Edata>();
            SetResponder<UserAuthorAnalysis>();
            AddParameter(UserAuthorAnalysis.PARAM_USER_KEY, data.DataKey);
        }
    }
}

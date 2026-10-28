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
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [Presence]
    [MultipleResponder]
    [XmlSerializable]
    [ResponderExtension(typeof (DetailResponderExtension), Category = ResponderCategory.Bentity)]
    [QueryString(PARAM_ID, typeof(Comb), true)]
    [GuidAttribute("3ed77403-d75f-4ae5-831d-1f1dd1d1990d")] //0374d73e5fd7e54a831d1f1dd1d1990d
    public sealed class Detail : AbstractDesignablePageControl<DetailResponderExtension>
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_ID = "id";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            string entityName = GetResponderExtension().EntityName;
            QueryOperation queryOperation = GetResponderExtension().QueryOperation;
            Edata data = GetDao().Load(entityName, QueryString.Get<Comb>(PARAM_ID));
            queryOperation.CheckDataRange(RunningContext, Principal.Current, data, false);
            current.Set(data);
            current.Set(data.DataKey);
            current.Set(queryOperation.GetRuntimeReadAccess(RunningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);

            current.Items.Add<Edata>(string.Empty, string.Empty)
                .AddDisplayName(new PlainMultilingualText("详情数据"))
                .AddSpecs(GetResponderExtension().BentityOperation.ToSpecs());

            current.Add<BentityRuntimeAccess>(String.Empty, new PlainMultilingualText("详情字段权限"))
                .Add<DataKey>(string.Empty, new PlainMultilingualText("详情数据全键"));
        }
    }
}
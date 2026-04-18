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

using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Operational;
using Ea.Web.Responsive;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 数据岛式单数据页面
    /// </summary>
    [Presence]
    [MultipleResponder]
    [XmlSerializable]
    [QueryString(PARAM_ID, typeof(Comb), true)]
    [QueryString(PARAM_OPERATION, typeof(Comb), true)]
    [ResponderExtension(typeof(IslandEdataResponderExtension), Category = ResponderCategory.Bentity)]
    [GuidAttribute("ac5d8a03-e74f-4bd1-acaa-6da5b4f536f0")] //038a5dac4fe7d14bacaa6da5b4f536f0
    public sealed class IslandEdata: AbstractDesignablePageControl<IslandEdataResponderExtension>
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_ID = "id";
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_OPERATION = "op";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Bentity bentity = GetResponderExtension().Bentity;
            DataKey dataKey = new DataKey(bentity.Entity.Sn, QueryString.Get<Comb>(PARAM_ID));

            DataIslandInquiry dataIslandInquiry = new DataIslandInquiry(RunningContext);
            Edata data = dataIslandInquiry.Get(RunningContext, dataKey);
            current.Set(data);

            BentityOperation operation = Service<IOperationService>().Get<BentityOperation>(QueryString.Get<Comb>(PARAM_OPERATION));

            current.Set(operation.GetRuntimeReadAccess(RunningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.Add<Edata>(string.Empty, new PlainMultilingualText("页面数据"), GetResponderExtension().Bentity.ToSpecs())
                .Add<BentityRuntimeAccess>(String.Empty, new PlainMultilingualText("页面字段权限"));
        }
    }
}

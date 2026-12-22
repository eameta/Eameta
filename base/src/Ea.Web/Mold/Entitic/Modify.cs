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

using Ea.Authorization;
using Ea.Data;
using Ea.Data.Island;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Web.UI.Presentation;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 
    /// </summary>
    [Presence]
    [MultipleResponder]
    [XmlSerializable]
    [ResponderExtension(typeof (ModifyResponderExtension), Category = ResponderCategory.Bentity)]
    [QueryString(PARAM_ID, typeof(Comb), true)]
    [GuidAttribute("3fd77403-b11a-4aa9-a858-a5b2e41c6982")] //0374d73f1ab1a94aa858a5b2e41c6982
    public sealed class Modify : AbstractDesignablePageControl<ModifyResponderExtension>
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

            ModifyResponderExtension modifyResponderExtension = GetResponderExtension();
            string entityName = modifyResponderExtension.EntityName;
            ModifyOperation modifyOperation = modifyResponderExtension.ModifyOperation;
            DataKey dataKey = new DataKey(modifyOperation.Bentity.Entity.Sn, QueryString.Get<Comb>(PARAM_ID));

            Edata data;
            // 回发时，从数据岛直接获取当前正在编辑的数据，无须执行编辑前装填
            if (!new DataIslandInquiry(RunningContext).TryGet(RunningContext, dataKey, false, out data))
            {
                data = GetDao().Load(entityName, QueryString.Get<Comb>(PARAM_ID));

                using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, true))
                {
                    dataIslandBatcher.Modify(data.DataKey, data.ToKeyValuePairs());

                    // 编辑前装填
                    if (modifyOperation.Prefilling != null && !modifyOperation.Prefilling.IsEmpty)
                    {
                        ExpressionContext ec = ExpressionContext.Create(RunningContext, modifyOperation.Prefilling.ExpressionResource);
                        ec.VariableSources.Set(modifyOperation.Prefilling.TargetSourcePrefix, data);
                        modifyOperation.Prefilling.Fill(RunningContext, ec);
                    }

                    dataIslandBatcher.Commit();
                }
                RunningContext.SaveDataIsland();

                data = new DataIslandInquiry(RunningContext).Get(RunningContext, dataKey);
            }
            modifyOperation.CheckDataRange(RunningContext, Principal.Current, data, false);
            current.Set(data);

            current.Set(modifyOperation.GetRuntimeWriteAccess(RunningContext));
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
                .AddDisplayName(new PlainMultilingualText("页面修改数据"))
                .AddSpecs(GetResponderExtension().BentityOperation.ToSpecs());
            current.Add<BentityRuntimeAccess>();
        }
    }
}
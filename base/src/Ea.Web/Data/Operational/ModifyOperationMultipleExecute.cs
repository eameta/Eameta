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

using Ea.Api;
using Ea.Authorization;
using Ea.Background.Tasking;
using Ea.Data.Island;
using Ea.Data.Operational;
using Ea.Operational;
using Ea.Web.Background.Tasking;
using Ea.Web.Mold.Entitic;
using System.Runtime.InteropServices;
using System.Threading;

namespace Ea.Web.Data.Operational
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_OPERATION, typeof(Comb), true)]
    [QueryString(PARAM_KEY, typeof(DataKey), true)]
    [QueryString(PARAM_FILLING, typeof(DataPrefilling), false)]
    [GuidAttribute("8e429b03-96f2-4668-badc-373f31416905")] //039b428ef2966846badc373f31416905
    public class ModifyOperationMultipleExecute : AbstractApiHandler<ApiErrCodeMsgReturn, CodeMsg>
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_OPERATION = "op";

        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_KEY = "key";

        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_FILLING = "filling";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override CodeMsg Process()
        {
            ModifyOperation modifyOperation = RunningContext.Service<IOperationService>().Get<ModifyOperation>(QueryString.Get<Comb>(PARAM_OPERATION));
            if (!modifyOperation.Check(RunningContext, true))
            {
                // 提前判断无权限，提高效率
                return CodeMsg.Create("Unauthorized", "无权限");
            }

            DataKey dataKey = QueryString.Get<DataKey>(PARAM_KEY);
            if (modifyOperation.Bentity.Entity.Sn != dataKey.EntitySn)
            {
                return CodeMsg.Create("ArgumentError", "参数错误");
            }

            Edata data = Inquiry.Get(RunningContext, dataKey);
            if (!modifyOperation.CheckDataRange(RunningContext, Principal.Current, data, true))
            {
                return CodeMsg.Create("Unauthorized", "无权限");
            }

            using (DataIslandBatcher dataIslandBatcher = DataIslandBatcher.OpenInherit(RunningContext, true))
            {
                // 装填
                DataPrefilling dataPrefilling;
                if (QueryString.TryGet(PARAM_FILLING, out dataPrefilling))
                {
                    dataPrefilling.Fill(RunningContext, data);
                }
                dataIslandBatcher.Modify(data.DataKey, data.Diff());
                dataIslandBatcher.Commit();
            }

            Transact("", trc => modifyOperation.Execute(trc, data.Id));

            return CodeMsg.CreateOk();
        }
    }
}

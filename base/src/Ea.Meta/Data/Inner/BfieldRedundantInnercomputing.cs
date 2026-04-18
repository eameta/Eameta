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
using System.Collections.Generic;
using System.Reflection;
using Ea.Data.Expressive;
using Ea.Data.Island;
using Ea.Expressive;

namespace Ea.Data.Inner
{
    /// <summary>
    /// 冗余字段计算
    /// </summary>
    public sealed class BfieldRedundantInnercomputing : AbstractInnercomputing
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly AbstractNativeBfield bfield;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        internal BfieldRedundantInnercomputing(AbstractNativeBfield bfield)
            : base(MetaUtil.BuildPath(bfield) + "|" + nameof(AbstractNativeBfield.IsRedundant), bfield.GetRedundantDependentFields(), bfield.EntityFields)
        {
#if DEBUG
            Debug.AssertIsNotNull(bfield);
#endif
            this.bfield = bfield;
        }

        /// <summary>
        /// 
        /// </summary>
        public AbstractNativeBfield Bfield
        {
            get { return bfield; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string GetDesigningDisplayName(IRunningContext runningContext)
        {
            return bfield.GetDesigningDisplayName(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="updatedFields"></param>
        protected override void Execute(IRunningContext runningContext, Edata data, EntityFieldBits updatedFields)
        {
            IList<EntityField> sourceFields = Bfield.BfieldOfRedundantSource.EntityFields;
            IList<EntityField> targetFields = Bfield.EntityFields;

            DataKey redundantSourceKey = data.GetDataKey(Bfield.RedundantSiciteBfield.EntitySicite);
            if (redundantSourceKey.IsEmpty)
            {
                // 清空数据
                for (int i = 0; i < targetFields.Count; i++)
                {
                    data[targetFields[i].Name] = targetFields[i].InitialObjectValue;
                }
            }
            else
            {
                Edata redundantSourceData = new DataIslandInquiry(runningContext).Get(runningContext, redundantSourceKey);
                for (int i = 0; i < sourceFields.Count; i++)
                {
                    data[targetFields[i].Name] = redundantSourceData[sourceFields[i].Name];
                }
            }
            runningContext.GetDataIsland().Set(data.DataKey, data.Diff());
        }
    }
}

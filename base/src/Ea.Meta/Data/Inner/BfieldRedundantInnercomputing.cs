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

            Edata redundantSourceData = Bfield.RedundantCiteBfield is IntCiteBfield intCiteBfield
                ? GetIntCiteSourceData(runningContext, data, intCiteBfield)
                : GetSiciteSourceData(runningContext, data);

            if (redundantSourceData == null)
            {
                // 清空数据
                for (int i = 0; i < targetFields.Count; i++)
                {
                    data[targetFields[i].Name] = targetFields[i].InitialObjectValue;
                }
            }
            else
            {
                for (int i = 0; i < sourceFields.Count; i++)
                {
                    data[targetFields[i].Name] = redundantSourceData[sourceFields[i].Name];
                }
            }
            runningContext.GetDataIsland().Set(data.DataKey, data.Diff());
        }

        /// <summary>
        /// 获取引用单表来源数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private Edata GetSiciteSourceData(IRunningContext runningContext, Edata data)
        {
            DataKey redundantSourceKey = data.GetDataKey(Bfield.RedundantSiciteBfield.EntitySicite);
            if (redundantSourceKey.IsEmpty)
            {
                return null;
            }
            return new DataIslandInquiry(runningContext).Get(runningContext, redundantSourceKey);
        }

        /// <summary>
        /// 获取字典关联来源数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="intCiteBfield"></param>
        /// <returns></returns>
        private Edata GetIntCiteSourceData(IRunningContext runningContext, Edata data, IntCiteBfield intCiteBfield)
        {
            EntityIntCite entityIntCite = intCiteBfield.EntityIntCite;
            Bentity targetBentity = intCiteBfield.TargetBentity;
            int intId = data.GetInt32(entityIntCite.LocalIdFieldName);
            if (intId == targetBentity.Entity.IntIdEmpty)
            {
                return null;
            }

            // 来源字段是长数据时，查询字典数据必须一并加载，否则复制到冗余字段后值为空
            if (IsIncludeLob())
            {
                return runningContext.Actuator<IDao>()
                    .CreateCriteria(targetBentity.EntityName, true)
                    .Add(targetBentity.Entity.IntIdField.BuildEq(null, null, intId))
                    .UniqueResult();
            }

            DataIntKey dataIntKey = new DataIntKey(targetBentity.Entity.Sn, intId);
            return Inquiry.TryGet(runningContext, dataIntKey, out Edata redundantSourceData) ? redundantSourceData : null;
        }

        /// <summary>
        /// 冗余来源字段是否包含长数据
        /// </summary>
        /// <returns></returns>
        private bool IsIncludeLob()
        {
            foreach (EntityField field in Bfield.BfieldOfRedundantSource.EntityFields)
            {
                if (field.IsLob)
                {
                    return true;
                }
            }
            return false;
        }
    }
}

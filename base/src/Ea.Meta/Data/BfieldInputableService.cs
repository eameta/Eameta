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

using Ea.Data.Computing;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IBfieldInputableService), typeof(IBentityService), typeof(IBentityComputingService))]
    sealed class BfieldInputableService : AbstractService, IBfieldInputableService
    {
        private Dictionary<Comb, List<MetaModelKey>> uninputables;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public bool GetIsInputable(Bfield bfield)
        {
            ArgumentValidation.CheckNull(nameof(bfield), bfield);
            return !uninputables.ContainsKey(bfield.Id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        private void SetUninputable(Bfield bfield)
        {
            CUtil.EnsureList(uninputables, bfield.Id).Add(MetaUtil.BuildKey(bfield));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        /// <param name="metaModelKey"></param>
        private void SetUninputable(Bfield bfield, MetaModelKey metaModelKey)
        {
            CUtil.EnsureList(uninputables, bfield.Id).Add(metaModelKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            uninputables = new Dictionary<Comb, List<MetaModelKey>>();

            // 所有无先决条件的公式目标字段，都是不可输入的
            foreach (Bentity bentity in runningContext.Service<IBentityService>().Configurator.Bentities)
            {
                foreach(Bfield bfield in bentity.Fields)
                {
                    AbstractNativeBfield nativeBfield = bfield as AbstractNativeBfield;

                    if (nativeBfield == null)
                    {
                        continue;
                    }

                    // 与主表同步且无先决条件
                    if (nativeBfield.HasSameAsParentBfield(runningContext)
                        && Expression.IsNullOrEmpty(nativeBfield.SameAsParentPrecondition))
                    {
                        SetUninputable(bfield);
                        continue;
                    }

                    // 冗余字段
                    if (nativeBfield.IsRedundant)
                    {
                        SetUninputable(bfield);
                        continue;
                    }

                    // 无条件公式
                    if (nativeBfield.Formula != null && Expression.IsNullOrEmpty(nativeBfield.Formula.Precondition))
                    {
                        SetUninputable(bfield);
                        continue;
                    }

                    if (bfield is AbstractFieldBfield fieldBfield)
                    {
                        // 无条件子表聚合
                        if (fieldBfield.ChildAggregation != null && Expression.IsNullOrEmpty(fieldBfield.ChildAggregation.Precondition))
                        {
                            SetUninputable(bfield);
                            continue;
                        }

                        // 文本长度
                        if (fieldBfield is AbstractLongTextBfield longTextBfield && longTextBfield.LengthBfield != null)
                        {
                            // 注意：这里不能调用continue
                            SetUninputable(longTextBfield.LengthBfield);
                        }

                        // 同步存储字段（由关联字段同步写入维护，不能人工输入）
                        if (fieldBfield.EntityField != null && fieldBfield.EntityField.LinkedByField != null)
                        {
                            SetUninputable(bfield);
                            continue;
                        }
                    }
                }

                if (bentity.Type == BentityType.Tree)
                {
                    EntityTree tree = bentity.Entity.Tree;

                    Bfield bfield;
                    if (bentity.Fields.TryGetByEntityItem(tree.TreecodeFieldName, out bfield))
                    {
                        SetUninputable(bfield);
                    }
                    if (bentity.Fields.TryGetByEntityItem(tree.LevelFieldName, out bfield))
                    {
                        SetUninputable(bfield);
                    }
                    if (bentity.Fields.TryGetByEntityItem(tree.ChildCountFieldName, out bfield))
                    {
                        SetUninputable(bfield);
                    }
                }
            }

            // 所有表间计算的目标字段，都是不可输入的
            // TODO: 需要考虑依存计算模型里的装填目标字段，因为可输入性是可以限制装填选择目标的，而依存里面也用了装填，自身锁定会导致无法配置两个装填项
            // 所以可能需要设定，依存的目标表整体都是不可输入的，依存的装填设置特殊标志来跳过限制即可。
            // 关于依存目标表整体不可输入，是为了避免自动数据和人工输入数据混在一起，逻辑上混乱
            foreach(BentityComputing computing in runningContext.Service<IBentityComputingService>().All)
            {
                foreach(Duality<Bfield, MetaModelKey> bfieldAndFrom in computing.GetTargetInputBfields(runningContext))
                {
                    SetUninputable(bfieldAndFrom.One, bfieldAndFrom.Two);
                }
            }
        }
    }
}

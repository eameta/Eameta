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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Expressive;
using Ea.Data.Triggering;
using Ea.Xml;

namespace Ea.Data.Computing.Dependent
{
    /// <summary>
    /// 依赖模型，来源被目标依赖，通过来源生成目标数据
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c1d67403-fe4e-4dcc-a976-dbdd9fb2e099")] //0374d6c14efecc4da976dbdd9fb2e099
    public sealed class DependentComputing: BentityComputing
    {
        private DependentComputingTargetFilling filling;

        /// <summary>
        /// 目标线索字段
        /// </summary>
        public string TargetIdCiteBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 目标线索字段
        /// </summary>
        public AbstractIdCiteBfield TargetIdCiteBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public DependentComputingTargetFilling Filling
        {
            get { return filling ??= new() { Parent = this }; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                filling = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            if (IsRunning || !String.IsNullOrEmpty(TargetIdCiteBfieldName))
            {
                TargetIdCiteBfield = TargetBentity.Get(TargetIdCiteBfieldName).As<AbstractIdCiteBfield>();
            }

            if (Filling != null)
            {
                Filling.EnsureInitialized(runningContext);
                SourceListenFields.Merge(Filling.DefaultSourceFieldBits);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        protected override ICriteria CreateTargetCriteriaImpl(IRunningContext runningContext, Edata source)
        {
            ICriteria criteria = base.CreateTargetCriteriaImpl(runningContext, source);
            // 加入目标条件
            criteria.Add(TargetIdCiteBfield.CreateEqCondition(TargetSourcePrefix, null, SourceBentity.IdBfield, SourceSourcePrefix, null), true);
            return criteria;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="triggers"></param>
        protected override void AddTriggers(IRunningContext runningContext, ICollection<IDataTrigger> triggers)
        {
            Comb templateId = Id;

            // 新增
            triggers.Add(new DependentComputingTrigger(templateId.Xor(DataStatus.New), DataStatus.New, this, null));
            // 删除
            triggers.Add(new DependentComputingTrigger(templateId.Xor(DataStatus.Deleting), DataStatus.Deleting, this, null));

            // 修改
            Comb existingTemplateId = templateId.Xor(DataStatus.Existing);
            foreach (JoinEntityFieldBits joinEntityFieldBits in SourceListenFields)
            {
                Comb id = existingTemplateId.Xor(joinEntityFieldBits.JoinSequence.ToString());
                triggers.Add(new DependentComputingTrigger(id, DataStatus.Existing, this, joinEntityFieldBits));
            }
        }
    }
}

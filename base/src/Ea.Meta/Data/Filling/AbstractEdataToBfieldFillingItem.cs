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
using System.Text;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractEdataToBfieldFillingItem: AbstractEdataToAnyFillingItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string TargetBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bfield TargetBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            TargetBfield = Parent.TargetBentity.Get(TargetBfieldName);
        }

        /// <summary>
        /// 收集目标字段版本检查字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fieldNames"></param>
        protected override void CollectTargetCheckVersionFieldNames(IRunningContext runningContext, ICollection<string> fieldNames)
        {
            Bfield targetBfield = TargetBfield;
            if (targetBfield == null)
            {
                base.CollectTargetCheckVersionFieldNames(runningContext, fieldNames);
                return;
            }
            foreach (EntityField field in targetBfield.EntityFields)
            {
                if (!field.IsLob && !fieldNames.Contains(field.Name))
                {
                    fieldNames.Add(field.Name);
                }
            }
            CollectTargetReadFieldNames(runningContext, fieldNames);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        protected override void Empty(IRunningContext runningContext, ExpressionContext expressionContext, string targetName)
        {
            Edata target = expressionContext.VariableSources.Get<Edata>(runningContext, targetName);
            TargetBfield.Empty(target);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            if (string.IsNullOrEmpty(ModelComment))
            {
                return $"{GetSourceDesigningDisplayName(runningContext)} → {TargetBfield.GetDesigningDisplayName(runningContext)}";
            }
            else
            {
                return $"{GetSourceDesigningDisplayName(runningContext)} → {TargetBfield.GetDesigningDisplayName(runningContext)} | {ModelComment}";
            }
        }

        #region 分析模型的依赖情况

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParseDependantImpl(IRunningContext runningContext, IMetaModel targetModel)
        {
            (MetaModelDependentLevel level, IMetaModel model) = base.ParseDependantImpl(runningContext, targetModel);
            if (level == MetaModelDependentLevel.Strong)
            {
                return (level, model);
            }

            // 装填目标字段属强依赖：字段被删除后装填项无法工作，只能删除装填项
            return Max((level, model), GetHardBfieldDependant(targetModel, TargetBfield));
        }

        #endregion
    }
}

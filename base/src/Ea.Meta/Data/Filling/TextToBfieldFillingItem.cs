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
using Ea.Expressive;
using Ea.Meta;
using Ea.Text;
using Ea.Xml;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 文本组装到字段装填
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("30fa7d03-484a-4b80-8aec-9a99845c279e")] //037dfa304a48804b8aec9a99845c279e
    public sealed class TextToBfieldFillingItem: AbstractAnyToBfieldFillingItem
    {
        private TextBuilding textBuilding;

        /// <summary>
        /// 
        /// </summary>
        public TextBuilding TextBuilding
        {
            get => textBuilding ?? SetTextBuilding(new TextBuilding());
            set => SetTextBuilding(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private TextBuilding SetTextBuilding(TextBuilding value)
        {
            textBuilding = value;
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(TextBuilding);
            }
            return textBuilding;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            TextBuilding.Initialize(runningContext);
        }

        /// <summary>
        /// 精确收集文本构建引用的来源字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceFieldBits"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        protected override void MergeSourceFieldBits(IRunningContext runningContext, JoinFieldBits sourceFieldBits, ExpressionResource expressionResource, string sourcePrefix)
        {
            TextBuilding.CollectSourceFieldBits(runningContext, sourceFieldBits, expressionResource, sourcePrefix);
        }

        /// <summary>
        /// 精确收集文本构建读取的目标字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fieldNames"></param>
        protected override void CollectTargetReadFieldNames(IRunningContext runningContext, ICollection<string> fieldNames)
        {
            MergeTargetFieldBits(runningContext, fieldNames, delegate(JoinFieldBits bits)
            {
                TextBuilding.CollectSourceFieldBits(runningContext, bits, ExpressionResource, Parent.TargetSourcePrefix);
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        /// <param name="fillingSettings"></param>
        protected override void Fill(IRunningContext runningContext, ExpressionContext expressionContext, string targetName, FillingSettings fillingSettings)
        {
            string text = TextBuilding.Build(runningContext, expressionContext);

            Edata targetData = expressionContext.VariableSources.Get<Edata>(runningContext, targetName);
            if (TargetBfield.EntityFields.Count == 1)
            {
                EntityField entityField = TargetBfield.EntityFields[0];
                targetData[entityField.Name] = text;
            }
        }
    }
}

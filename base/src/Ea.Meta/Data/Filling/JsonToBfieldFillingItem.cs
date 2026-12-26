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
using Ea.Json;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Filling
{
    /// <summary>
    /// Json到字段装填
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("8d397803-182a-454f-9099-2f50532c5825")] //0378398d2a184f4590992f50532c5825
    public sealed class JsonToBfieldFillingItem: AbstractAnyToBfieldFillingItem
    {
        private JsonBuilding jsonBuilding;

        /// <summary>
        /// 
        /// </summary>
        public JsonBuilding JsonBuilding
        {
            get => jsonBuilding ?? SetJsonBuilding(new JsonBuilding());
            set => SetJsonBuilding(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private JsonBuilding SetJsonBuilding(JsonBuilding value)
        {
            jsonBuilding = value;
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(JsonBuilding);
            }
            return jsonBuilding;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
        }

        /// <summary>
        /// 精确收集 Json 构建引用的来源字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceFieldBits"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        protected override void MergeSourceFieldBits(IRunningContext runningContext, JoinFieldBits sourceFieldBits, ExpressionResource expressionResource, string sourcePrefix)
        {
            JsonBuilding.RootNode.CollectSourceFieldBits(runningContext, sourceFieldBits, expressionResource, sourcePrefix);
        }

        /// <summary>
        /// 精确收集 Json 构建读取的目标字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="fieldNames"></param>
        protected override void CollectTargetReadFieldNames(IRunningContext runningContext, ICollection<string> fieldNames)
        {
            MergeTargetFieldBits(runningContext, fieldNames, delegate(JoinFieldBits bits)
            {
                JsonBuilding.RootNode.CollectSourceFieldBits(runningContext, bits, ExpressionResource, Parent.TargetSourcePrefix);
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
            JsonNode json = JsonBuilding.Build(runningContext, expressionContext);

            Edata targetData = expressionContext.VariableSources.Get<Edata>(runningContext, targetName);
            if (TargetBfield.EntityFields.Count == 1)
            {
                EntityField entityField = TargetBfield.EntityFields[0];
                targetData[entityField.Name] = json.ToJsonString();
            }
        }
    }
}

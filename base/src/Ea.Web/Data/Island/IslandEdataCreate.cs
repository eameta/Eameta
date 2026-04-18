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
using Ea.Data;
using Ea.Expressive;
using Ea.Json;
using Ea.Xml;

namespace Ea.Web.Data.Island
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("ffd67403-0b0f-4b58-861a-e19056d9294f")] //0374d6ff0f0b584b861ae19056d9294f
    public sealed class IslandEdataCreate
    {
        /// <summary>
        /// 
        /// </summary>
        public IslandEdataCreate()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="createInstruction"></param>
        internal IslandEdataCreate(IRunningContext runningContext, Edata data, IslandCreateInstruction createInstruction)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
            Debug.AssertIsNotNull(data);
#endif
            EntitySn = data.Entity.Sn;
            DataId = data.Id;
            Data = data.ToJson(runningContext.Kernel);

            Bentity bentity = runningContext.Service<IBentityService>().Get(data.EntityName);
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, bentity.ExpressionResource);
            expressionContext.VariableSources.Set(string.Empty, data);
            JsonDictionary dataFieldsJson = Data[Data.Count - 1].As<JsonDictionary>();
            // 计算初始值
            Expression deletingPrecondition = Expression.And(createInstruction?.DeletingPrecondition, bentity.DeletingPrecondition);
            if (!Expression.IsNullOrEmpty(deletingPrecondition))
            {
                bool deletingValue = deletingPrecondition.Evaluate<bool>(runningContext, expressionContext);
                dataFieldsJson.Add(deletingPrecondition.ToString(), deletingValue);
            }
            // 计算动态可编辑性
            foreach (Bfield bfield in bentity.Fields)
            {
                if (bfield.HasEditingDynamicCondition())
                {
                    dataFieldsJson.Add("#" + bfield.Name, bfield.GetEditingDynamicCondition().Evaluate<bool>(runningContext, expressionContext));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public int EntitySn
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb DataId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public JsonArray Data

        {
            get;
            set;
        }
    }
}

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

using Ea.Expressive;
using Ea.Json;
using Ea.Xml;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Ea.Acting;

namespace Ea.Json
{
    /// <summary>
    /// 组装Json动作
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("e6627803-619f-4427-8c85-b2ddf4a26392")] //037862e69f6127448c85b2ddf4a26392
    public sealed class JsonBuildingAction: Action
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
        /// 目标对象参数名
        /// </summary>
        public string TargetName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeSelf(IRunningContext runningContext)
        {
            base.InitializeSelf(runningContext);
            JsonBuilding.Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        protected override void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            JsonObject json = JsonBuilding.Build(runningContext, expressionContext);
            expressionContext.Parameters.Replace(TargetName, json);
        }
    }
}

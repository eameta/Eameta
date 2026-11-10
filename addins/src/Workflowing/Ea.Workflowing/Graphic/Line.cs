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

using Ea.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Graphic
{
    /// <summary>
    /// 单线流程
    /// </summary>
    public sealed class Line : IEnumerable<Node>
    {
        private readonly List<Node> nodes = new List<Node>();

        /// <summary>
        /// 连接弧
        /// </summary>
        public Transition Transition
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="node"></param>
        public void Add(Node node)
        {
            ArgumentValidation.CheckNull(nameof(node), node);
            nodes.Add(node);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public JsonArray ToJson(IRunningContext runningContext)
        {
            JsonArray json = new JsonArray();
            AddJson(runningContext, json);
            return json;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="jsonArray"></param>
        internal void AddJson(IRunningContext runningContext, JsonArray jsonArray)
        {
            if (Transition != null)
            {
                JsonObject conditionNodeJson = new JsonObject()
                    .AddValue(nameof(Type), nameof(Transition))
                    .AddValue(nameof(Transition.Id), Transition.Id.ToString())
                    .AddValue(nameof(Transition.DisplayName), Transition.DisplayName.Get(runningContext))
                    .AddValue("Content", Transition.GetDesigningPrompt(runningContext))
                    .AddValueIfNotNullOrEmpty(nameof(Transition.Error), Transition.Error);
                jsonArray.Add(conditionNodeJson);
            }

            foreach (Node node in this)
            {
                node.AddJson(runningContext, jsonArray);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerator<Node> GetEnumerator()
        {
            return nodes.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}

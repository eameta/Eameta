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
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Graphic
{
    /// <summary>
    /// 分支节点
    /// </summary>
    public class BranchNode: Node
    {
        /// <summary>
        /// 
        /// </summary>
        public List<Line> Lines
        {
            get;
        } = new List<Line>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="jsonDictionary"></param>
        /// <param name="parentLine"></param>
        protected override void OnAddedJson(IRunningContext runningContext, JsonDictionary jsonDictionary, JsonArray parentLine)
        {
            JsonArray jsonArray = new JsonArray();
            jsonDictionary.Add(nameof(Lines), jsonArray);
            foreach (Line line in Lines)
            {
                JsonArray nodes = new JsonArray();
                jsonArray.Add(nodes);
                line.AddJson(runningContext, nodes);
            }
        }
    }
}

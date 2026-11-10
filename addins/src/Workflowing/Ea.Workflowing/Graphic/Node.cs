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
    /// 节点
    /// </summary>
    public class Node
    {
        /// <summary>
        /// 
        /// </summary>
        public Activity Activity
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="jsonArray"></param>
        internal void AddJson(IRunningContext runningContext, JsonArray jsonArray)
        {
            JsonObject dic = new JsonObject();
            jsonArray.Add(dic);

            dic.AddValue(nameof(Activity.Id), Activity.Id.ToString())
                .AddValue(nameof(Activity.DisplayName), Activity.DisplayName.Get(runningContext))
                .AddValue(nameof(Type), Activity.GetType().Name)
                .AddValueIfNotNullOrEmpty(nameof(Activity.Error), Activity.Error);
            if (Activity is ManualActivity manualActivity)
            {
                dic.AddValue(nameof(ManualActivity.ManualType), manualActivity.ManualType.ToString());

                // 主办人
                if (manualActivity.Executors.Count > 0)
                {
                    JsonArray arrayJson = new JsonArray();
                    foreach (ManualActivityParticipant executor in manualActivity.Executors)
                    {
                        string text = executor.ModelComment;
                        if (string.IsNullOrEmpty(text))
                        {
                            text = executor.GetDesigningPrompt(runningContext);
                        }
                        arrayJson.Add(text);
                    }
                    dic.Add(nameof(ManualActivity.Executors), arrayJson);
                }

                // 抄送人
                if (manualActivity.Ccs.Count > 0)
                {
                    JsonArray arrayJson = new JsonArray();
                    foreach (ManualActivityParticipant cc in manualActivity.Ccs)
                    {
                        string text = cc.ModelComment;
                        if (string.IsNullOrEmpty(text))
                        {
                            text = cc.GetDesigningPrompt(runningContext);
                        }
                        arrayJson.Add(text);
                    }
                    dic.Add(nameof(ManualActivity.Ccs), arrayJson);
                }

                // 候补人
                if (manualActivity.Alternates.Count > 0)
                {
                    JsonArray arrayJson = new JsonArray();
                    foreach (ManualActivityParticipant alternate in manualActivity.Alternates)
                    {
                        string text = alternate.ModelComment;
                        if (string.IsNullOrEmpty(text))
                        {
                            text = alternate.GetDesigningPrompt(runningContext);
                        }
                        arrayJson.Add(text);
                    }
                    dic.Add(nameof(ManualActivity.Alternates), arrayJson);
                }
            }

            OnAddedJson(runningContext, dic, jsonArray);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="jsonDictionary"></param>
        /// <param name="parentLine"></param>
        protected virtual void OnAddedJson(IRunningContext runningContext, JsonObject jsonDictionary, JsonArray parentLine)
        {
        }
    }
}

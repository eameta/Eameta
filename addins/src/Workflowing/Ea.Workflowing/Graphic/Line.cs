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
                JsonDictionary conditionNodeJson = new JsonDictionary()
                    .Add(nameof(Type), nameof(Transition))
                    .Add(nameof(Transition.Id), Transition.Id.ToString())
                    .Add(nameof(Transition.DisplayName), Transition.DisplayName.Get(runningContext))
                    .Add("Content", Transition.GetDesigningPrompt(runningContext))
                    .AddIfNotNullOrEmpty(nameof(Transition.Error), Transition.Error);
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

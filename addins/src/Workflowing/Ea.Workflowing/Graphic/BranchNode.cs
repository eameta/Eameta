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

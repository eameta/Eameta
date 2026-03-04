using Ea.Authorization;
using Ea.Json;
using Ea.Web.Authorization;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    [DesignIgnoreAttribute]
    [SystemRoleAdd(SystemRoles.Diagnosticians)]
    [GuidAttribute("f5a89003-587f-49e3-85ba-b072c86a0244")] //0390a8f57f58e34985bab072c86a0244
    internal sealed class RuntimeUpdatePeep : AbstractHttpHandler
    {
        /// <summary>
        /// 
        /// </summary>
        protected override void ProcessRequest()
        {
            JsonDictionary json = new JsonDictionary();
            try
            {
                RuntimePackageUpdater updater = Program.PeepUpdate();
                if (updater == null)
                {
                    json.Add("isEnd", true).Add("errcode", 0).Add("msgs", new JsonArray());
                }
                else
                {
                    json.Add("isEnd", updater.IsCompleted)
                        .Add("errcode", updater.HasError ? 1 : 0)
                        .Add("msgs", BuildMsgs(updater.GetMessages()));
                }
            }
            catch(Exception ex)
            {
                json.Add("isEnd", true)
                    .Add("errcode", 1)
                    .Add("msgs", BuildMsgs(new List<(string, bool)>() { (EaException.MessageAndStack(ex), true) }));
            }
            ReturnJson(json);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="msgs"></param>
        /// <returns></returns>
        private static JsonArray BuildMsgs(List<(string, bool)> msgs)
        {
            JsonArray results = new JsonArray();
            foreach(var msg in msgs)
            {
                results.Add(new JsonArray().Add(msg.Item1).Add(msg.Item2));
            }
            return results;
        }
    }
}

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
using System.Reflection;
using System.Text;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DynamicPresenceManager
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly IDictionary<Comb, IDynamicPresence> idMap = new Dictionary<Comb, IDynamicPresence>();
        private readonly IDictionary<Type, List<IDynamicPresence>> hostTypeListMap = new Dictionary<Type, List<IDynamicPresence>>();

        private readonly IList<IDynamicPresence> empties = new List<IDynamicPresence>().AsReadOnly();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private DynamicPresenceManager(Kernel kernel)
        {
            foreach(IDynamicPresence dynamicPresence in kernel.Extension.CreateInstances<IDynamicPresence>())
            {
                idMap.Add(dynamicPresence.Id, dynamicPresence);
                CUtil.EnsureGet<Type, List<IDynamicPresence>>(hostTypeListMap, dynamicPresence.HostType).Add(dynamicPresence);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IDynamicPresence GetDynamicPresence(Comb id)
        {
            ArgumentValidation.CheckEmpty(nameof(id), id);
            return GetDynamicPresenceImpl(id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private IDynamicPresence GetDynamicPresenceImpl(Comb id)
        {
            try
            {
                return idMap[id];
            }
            catch(Exception ex)
            {
                throw new EaException(string.Format("Cannot find dynamic presence by id {0}.", id), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal string Inspect()
        {
            StringBuilder builder = new StringBuilder();

            foreach(IDynamicPresence dynamicPresence in idMap.Values)
            {
                builder.Append(dynamicPresence.Id).Append(" : ").Append(dynamicPresence.GetType().ToString()).AppendLine();
            }

            return builder.ToString();
        }

        /// <summary>
        /// 加载动态布局
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="root"></param>
        internal void InternalLoad(IRunningContext runningContext, bool designing, Control parent, Control root)
        {
#if DEBUG
            Debug.AssertIsNotNull(runningContext);
            Debug.AssertIsNotNull(root);
#endif
            try
            {
                GetDynamicPresenceImpl(root.DynamicPresence).Load(runningContext, designing, parent, root);
            }
            catch(Exception ex)
            {
                Logger.Error(String.Format("Fail to load dynamic presence(Control:{0}, {1}, {2}).", root.GetType().Name, root.UniqueId, root.DynamicPresence), ex);
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="root"></param>
        /// <returns></returns>
        public IList<IDynamicPresence> Match(IRunningContext runningContext, Control root)
        {
            return Match(runningContext, root.GetType());
        }

        /// <summary>
        /// 查找与指定载体类型匹配的动态布局
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="hostType"></param>
        /// <returns></returns>
        public IList<IDynamicPresence> Match(IRunningContext runningContext, Type hostType)
        {
            if (hostTypeListMap.TryGetValue(hostType, out List<IDynamicPresence> list))
            {
                return list.AsReadOnly();
            }
            return empties;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static DynamicPresenceManager GetInstance(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<DynamicPresenceManager>(delegate { return new DynamicPresenceManager(kernel); });
        }
    }
}

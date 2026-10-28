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

using Ea.Data;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractDynamicPresence<T>: IDynamicPresence where T: Control
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        protected AbstractDynamicPresence()
        {
            Id = Util.GetTypeFixedId(GetType());
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetDisplayName(IRunningContext runningContext)
        {
            return runningContext.Kernel.Resource.GetString(GetType()) ?? GetType().Name;
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual Type HostType
        {
            get;
        } = typeof(T);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="host"></param>
        void IDynamicPresence.Load(IRunningContext runningContext, bool designing, Control parent, Control host)
        {
            try
            {
                Load(runningContext, designing, parent, (T)host);
                if (designing)
                {
                    host.IsDesigningControl = true;
                }
            }
            catch(Exception ex)
            {
                Logger.Error(ex);
                if (designing)
                {
                    host.IsDesigningControl = true;
                    host.Register(ex);
                    throw;
                }
                else
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designing"></param>
        /// <param name="parent"></param>
        /// <param name="host"></param>
        protected abstract void Load(IRunningContext runningContext, bool designing, Control parent, T host);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="host"></param>
        /// <returns></returns>
        public ICollection<ValueDisplay<Comb>> GetAllAppearances(IRunningContext runningContext, Control host)
        {
            List<ValueDisplay<Comb>> results = new List<ValueDisplay<Comb>>();
            AddAppearances(runningContext, host, results);
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="host"></param>
        /// <param name="collection"></param>
        protected virtual void AddAppearances(IRunningContext runningContext, Control host, ICollection<ValueDisplay<Comb>> collection)
        {
        }
    }
}

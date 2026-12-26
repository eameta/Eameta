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
using System.Text;

namespace Ea.Data.Computing
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BentityComputingTarget<T> : BentityComputingTarget where T : BentityComputing
    {
        private readonly Dictionary<Comb, T> idComputings = new Dictionary<Comb, T>();
        private readonly List<BentityComputing> computings = new List<BentityComputing>();
        private readonly List<T> innerComputings = new List<T>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntityName"></param>
        protected BentityComputingTarget(string targetEntityName): base(targetEntityName)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected List<T> InnerComputings
        {
            get { return innerComputings; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        public override sealed void Add(IRunningContext runningContext, BentityComputing computing)
        {
            Add(runningContext, (T) computing);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        public void Add(IRunningContext runningContext, T computing)
        {
            computings.Add(computing);
            innerComputings.Add(computing);
            idComputings[computing.Id] = computing;
            OnAdded(runningContext, computing);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        protected virtual void OnAdded(IRunningContext runningContext, T computing)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public override int ComputingCount
        {
            get { return computings.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override IList<BentityComputing> Computings
        {
            get { return computings.AsReadOnly(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public T GetComputing(Comb id)
        {
            return idComputings[id];
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public abstract class BentityComputingTarget
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntityName"></param>
        protected BentityComputingTarget(string targetEntityName)
        {
            TargetEntityName = targetEntityName;
        }

        /// <summary>
        /// 目标表
        /// </summary>
        public string TargetEntityName
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public Bentity TargetBentity
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public abstract int ComputingCount
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public abstract IList<BentityComputing> Computings
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        public abstract void Add(IRunningContext runningContext, BentityComputing computing);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void InitializeInternel(IRunningContext runningContext)
        {
            InitializeImpl(runningContext);
            TargetBentity = runningContext.Service<IBentityService>().Get(TargetEntityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void InitializeImpl(IRunningContext runningContext)
        {
        }
    }
}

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
using Ea.Collections;

namespace Ea.Data.Computing
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BentityComputingTargetBuilder<T, N>: BentityComputingTargetBuilder where T : BentityComputingTarget where N: BentityComputing
    {
        private readonly Dictionary<string, BentityComputingTarget> dictionary = new Dictionary<string, BentityComputingTarget>();

        /// <summary>
        /// 
        /// </summary>
        public override Type ComputingType
        {
            get { return typeof (N); }
        }

        /// <summary>
        /// 
        /// </summary>
        public override Type TargetType
        {
            get { return typeof(T); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        internal override sealed void AddComputing(IRunningContext runningContext, BentityComputing computing)
        {
            BentityComputingTarget target;
            if (!dictionary.TryGetValue(computing.TargetEntityName, out target))
            {
                dictionary.Add(computing.TargetEntityName, target = CreateTarget(computing.TargetEntityName));
            }
            target.Add(runningContext, computing);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        protected abstract T CreateTarget(string targetEntityName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal override sealed IEnumerable<BentityComputingTarget> Build(IRunningContext runningContext)
        {
            return dictionary.Values;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public abstract class BentityComputingTargetBuilder
    {
        /// <summary>
        /// 
        /// </summary>
        public abstract Type ComputingType { get; }

        /// <summary>
        /// 
        /// </summary>
        public abstract Type TargetType { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="computing"></param>
        internal abstract void AddComputing(IRunningContext runningContext, BentityComputing computing);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal abstract IEnumerable<BentityComputingTarget> Build(IRunningContext runningContext);
    }
}

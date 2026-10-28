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

namespace Ea.Data.Filling
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class BfieldFillingManager
    {
        private readonly Dictionary<Comb, IBfieldFilling> allFillings = new Dictionary<Comb, IBfieldFilling>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private BfieldFillingManager(Kernel kernel)
        {
            foreach(IBfieldFilling bfieldFilling in kernel.Extension.CreateInstances<IBfieldFilling>())
            {
                allFillings.Add(bfieldFilling.Id, bfieldFilling);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IBfieldFilling Get(Comb id)
        {
            return allFillings[id];
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourceBfieldType"></param>
        /// <returns></returns>
        public bool IsMatch(Type sourceBfieldType)
        {
            ArgumentValidation.CheckNull(nameof(sourceBfieldType), sourceBfieldType);
            foreach (IBfieldFilling bfieldFilling in allFillings.Values)
            {
                if (bfieldFilling.SourceType.IsAssignableFrom(sourceBfieldType))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourceBfieldType"></param>
        /// <param name="targetBfieldType"></param>
        /// <returns></returns>
        public bool IsMatch(Type sourceBfieldType, Type targetBfieldType)
        {
            ArgumentValidation.CheckNull(nameof(sourceBfieldType), sourceBfieldType);
            ArgumentValidation.CheckNull(nameof(targetBfieldType), targetBfieldType);
            foreach(IBfieldFilling bfieldFilling in allFillings.Values)
            {
                if (bfieldFilling.SourceType.IsAssignableFrom(sourceBfieldType)
                    && bfieldFilling.TargetType.IsAssignableFrom(targetBfieldType))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceBfield"></param>
        /// <param name="targetBfield"></param>
        /// <returns></returns>
        public bool IsMatch(IRunningContext runningContext, Bfield sourceBfield, Bfield targetBfield)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(sourceBfield), sourceBfield);
            ArgumentValidation.CheckNull(nameof(targetBfield), targetBfield);

            Type sourceBfieldType = sourceBfield.GetType(),
                  targetBfieldType = targetBfield.GetType();
            foreach (IBfieldFilling bfieldFilling in allFillings.Values)
            {
                if (!bfieldFilling.SourceType.IsAssignableFrom(sourceBfieldType) || !bfieldFilling.TargetType.IsAssignableFrom(targetBfieldType))
                {
                    continue;
                }

                if (bfieldFilling.IsMatch(runningContext, sourceBfield, targetBfield))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceBfield"></param>
        /// <param name="targetBfield"></param>
        /// <returns></returns>
        public List<IBfieldFilling> MatchAll(IRunningContext runningContext, Bfield sourceBfield, Bfield targetBfield)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(sourceBfield), sourceBfield);
            ArgumentValidation.CheckNull(nameof(targetBfield), targetBfield);

            List<IBfieldFilling> results = new List<IBfieldFilling>();
            Type sourceBfieldType = sourceBfield.GetType(),
                  targetBfieldType = targetBfield.GetType();
            foreach (IBfieldFilling bfieldFilling in allFillings.Values)
            {
                if (!bfieldFilling.SourceType.IsAssignableFrom(sourceBfieldType) || !bfieldFilling.TargetType.IsAssignableFrom(targetBfieldType))
                {
                    continue;
                }

                if (bfieldFilling.IsMatch(runningContext, sourceBfield, targetBfield))
                {
                    results.Add(bfieldFilling);
                }
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static BfieldFillingManager GetInstance(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<BfieldFillingManager>(delegate { return new BfieldFillingManager(kernel); });
        }
    }
}

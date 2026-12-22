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
using Ea.Operational;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Ea.Authorization
{
    /// <summary>
    /// 权限布局（为了快速进行权限合并计算）
    /// </summary>
    public sealed class RightLayout
    {
        private readonly Dictionary<Comb, int> itemPositions = new Dictionary<Comb, int>();
        private readonly Dictionary<string, Dictionary<string, int>> bfieldPositions = new ();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal RightLayout(IRunningContext runningContext)
        {
            int currentItemIndex = -1;

            foreach (Module module in runningContext.Service<IModuleService>().Modules)
            {
                itemPositions[module.Id] = ++currentItemIndex;
            }

            foreach (PurviewPoint purviewPoint in runningContext.Service<IPurviewPointService>().Points)
            {
                if (purviewPoint.IsAuthorizable)
                {
                    itemPositions[purviewPoint.Id] = ++currentItemIndex;
                }
            }

            foreach (Operation operation in runningContext.Service<IOperationService>().Operations)
            {
                if (operation.IsAuthorizable)
                {
                    itemPositions[operation.Id] = ++currentItemIndex;
                }
            }

            int currentBfieldIndex = -1;
            foreach (Bentity bentity in runningContext.Service<IBentityService>().GetModels(runningContext))
            {
                foreach (Bfield bfield in bentity.Fields)
                {
                    if (bfield.IsIndependentRight())
                    {
                        Dictionary<string, int> dict;
                        if (!bfieldPositions.TryGetValue(bentity.EntityName, out dict))
                        {
                            bfieldPositions.Add(bentity.EntityName, dict = new Dictionary<string, int>());
                        }
                        dict[bfield.Name] = ++currentBfieldIndex;
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public int ItemCount
        {
            get { return itemPositions.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public int GetItemPosition(Comb id)
        {
            return itemPositions[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="position"></param>
        /// <returns></returns>
        public bool TryGetItemPosition(Comb id, out int position)
        {
            return itemPositions.TryGetValue(id, out position);
        }

        /// <summary>
        /// 
        /// </summary>
        public int BfieldCount
        {
            get => bfieldPositions.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bfieldName"></param>
        /// <returns></returns>
        public int GetBfieldPosition(string entityName, string bfieldName)
        {
            return bfieldPositions[entityName][bfieldName];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bfieldName"></param>
        /// <param name="position"></param>
        /// <returns></returns>
        public bool TryGetBfieldPosition(string entityName, string bfieldName, out int position)
        {
            if (bfieldPositions.TryGetValue(entityName, out Dictionary<string, int> dict))
            {
                return dict.TryGetValue(bfieldName, out position);
            }

            position = -1;
            return false;
        }
    }
}

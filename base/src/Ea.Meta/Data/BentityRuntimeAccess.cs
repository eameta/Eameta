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

using Ea.Acting;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 数据读写权限
    /// </summary>
    [DataItemResource]
    [TypeAbbreviation(nameof(BentityRuntimeAccess))]
    [GuidAttribute("f6119d03-f030-4a69-9f60-0b75760c9ebc")] //039d11f630f0694a9f600b75760c9ebc
    public sealed class BentityRuntimeAccess
    {
        private readonly JoinBentity readables;
        private readonly JoinBentity writables;

        private readonly Dictionary<string, BfieldRuntimeAccess> bfields = new Dictionary<string, BfieldRuntimeAccess>();
        private readonly Dictionary<string, BentityRuntimeAccess> joinCache = new Dictionary<string, BentityRuntimeAccess>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="readables"></param>
        public BentityRuntimeAccess(JoinBentity readables, JoinBentity writables)
        {
            this.readables = readables;
            this.writables = writables;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool WritableIsNull
        {
            get => writables == null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinPrefix"></param>
        /// <returns></returns>
        public BentityRuntimeAccess GetJoin(string joinPrefix)
        {
            if (string.IsNullOrEmpty(joinPrefix))
            {
                return this;
            }

            BentityRuntimeAccess joinBra;
            if (!joinCache.TryGetValue(joinPrefix, out joinBra))
            {
                joinCache.Add(joinPrefix, joinBra = new BentityRuntimeAccess(readables.Joins.Get(joinPrefix), writables?.Joins.Get(joinPrefix)));
            }
            return joinBra;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfieldName"></param>
        /// <returns></returns>
        public BfieldRuntimeAccess EnsureGet(string bfieldName)
        {
            BfieldRuntimeAccess bfieldRuntimeAccess;
            if (!bfields.TryGetValue(bfieldName, out bfieldRuntimeAccess))
            {
                BfieldAccess access = BfieldAccess.None;
                bool isDynamic = false;
                if (readables.Fields.IsInclude(bfieldName))
                {
                    access = BfieldAccess.Readable;
                    if (writables != null && writables.Fields.IsInclude(bfieldName))
                    {
                        Bfield bfield = readables.Bentity.Fields.Get(bfieldName);

                        // 新增或修改任一可编辑即可
                        if (!bfield.DisableEditingAdd || !bfield.DisableEditingModify)
                        {
                            access |= BfieldAccess.Writable;

                            // 注意DisableEditingAdd和DisableEditingModify不相同，也算是动态
                            isDynamic = (bfield.DisableEditingAdd != bfield.DisableEditingModify)
                                || !Expression.IsNullOrEmpty(bfield.EditingStaticCondition)
                                || bfield.HasEditingDynamicCondition();
                        }
                    }
                }
                bfields.Add(bfieldName, bfieldRuntimeAccess = new BfieldRuntimeAccess(access, isDynamic));
            }
            return bfieldRuntimeAccess;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfieldName"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public BfieldRuntimeAccess EnsureGet(IRunningContext runningContext, string bfieldName, Edata data)
        {
            BfieldRuntimeAccess bfieldRuntimeAccess = EnsureGet(bfieldName);
            if (!bfieldRuntimeAccess.IsDynamic)
            {
                return bfieldRuntimeAccess;
            }

            Bfield bfield = readables.Bentity.Fields.Get(bfieldName);
            return bfield.EvaluateAccess(runningContext, data);
        }

        #region 简单创建 - 用于非操作场景

        /// <summary>
        /// 创建全字段的读写权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <returns></returns>
        public static BentityRuntimeAccess CreateAll(IRunningContext runningContext, Bentity bentity)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(bentity), bentity);
            return new BentityRuntimeAccess(JoinBentity.CreateAll(runningContext, bentity), JoinBentity.CreateAll(runningContext, bentity));
        }

        #endregion
    }
}

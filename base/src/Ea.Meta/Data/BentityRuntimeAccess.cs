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
using Ea.Authorization;
using Ea.Authorization.Field;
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
        private readonly IRunningContext runningContext;
        private readonly BfieldRightUsage usage;

        private readonly Dictionary<string, BfieldRuntimeAccess> bfields = new Dictionary<string, BfieldRuntimeAccess>();
        private readonly Dictionary<string, BentityRuntimeAccess> joinCache = new Dictionary<string, BentityRuntimeAccess>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="readables"></param>
        /// <param name="writables"></param>
        public BentityRuntimeAccess(JoinBentity readables, JoinBentity writables)
            : this(readables, writables, null, BfieldRightUsage.Query)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="readables"></param>
        /// <param name="writables"></param>
        /// <param name="runningContext">用于计算字段授权；为空时不启用字段授权</param>
        /// <param name="usage">字段授权的使用场景</param>
        public BentityRuntimeAccess(JoinBentity readables, JoinBentity writables, IRunningContext runningContext, BfieldRightUsage usage)
        {
            this.readables = readables;
            this.writables = writables;
            this.runningContext = runningContext;
            this.usage = usage;
        }

        /// <summary>
        /// 字段授权的使用场景
        /// </summary>
        public BfieldRightUsage Usage
        {
            get { return usage; }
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
                joinCache.Add(joinPrefix, joinBra = new BentityRuntimeAccess(readables.Joins.Get(joinPrefix), writables?.Joins.Get(joinPrefix), runningContext, usage));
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

                    if (runningContext != null)
                    {
                        // 合入字段授权（字段授权只会收紧访问范围）
                        BfieldPurviewTypes purviewTypes = readables.Bentity.Fields.Get(bfieldName).GetPurviewTypes(runningContext);
                        access = ApplyPurview(purviewTypes, access, out bool writableAllowed);
                        isDynamic = isDynamic && writableAllowed && access != BfieldAccess.None;
                    }
                }
                bfields.Add(bfieldName, bfieldRuntimeAccess = new BfieldRuntimeAccess(access, isDynamic));
            }
            return bfieldRuntimeAccess;
        }

        /// <summary>
        /// 把字段权限合入运行时访问性
        /// </summary>
        /// <param name="purviewTypes"></param>
        /// <param name="access"></param>
        /// <param name="writableAllowed">授权是否允许该场景下写入</param>
        /// <returns></returns>
        private BfieldAccess ApplyPurview(BfieldPurviewTypes purviewTypes, BfieldAccess access, out bool writableAllowed)
        {
            return ApplyPurview(purviewTypes, access, usage, out writableAllowed);
        }

        /// <summary>
        /// 把字段权限合入运行时访问性
        /// </summary>
        /// <param name="purviewTypes"></param>
        /// <param name="access"></param>
        /// <param name="usage"></param>
        /// <param name="writableAllowed">授权是否允许该场景下写入</param>
        /// <returns></returns>
        internal static BfieldAccess ApplyPurview(BfieldPurviewTypes purviewTypes, BfieldAccess access, BfieldRightUsage usage, out bool writableAllowed)
        {
            bool readable = (purviewTypes & BfieldPurviewTypes.Read) > 0;
            bool addable = (purviewTypes & BfieldPurviewTypes.Add) > 0;
            bool modifiable = (purviewTypes & BfieldPurviewTypes.Modify) > 0;

            writableAllowed = true;
            switch (usage)
            {
                case BfieldRightUsage.Add:
                    // 可见 = 查询位或新增位；可写 = 新增位
                    if (!readable && !addable)
                    {
                        return BfieldAccess.None;
                    }
                    writableAllowed = addable;
                    if (!addable)
                    {
                        access &= ~BfieldAccess.Writable;
                    }
                    return access;

                case BfieldRightUsage.Modify:
                    // 可见 = 查询位或修改位；可写 = 修改位
                    if (!readable && !modifiable)
                    {
                        return BfieldAccess.None;
                    }
                    writableAllowed = modifiable;
                    if (!modifiable)
                    {
                        access &= ~BfieldAccess.Writable;
                    }
                    return access;

                default:
                    // 查询场景只控制读取
                    return readable ? access : BfieldAccess.None;
            }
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
            BfieldRuntimeAccess evaluated = bfield.EvaluateAccess(runningContext, data);

            // 动态求值不能突破静态的字段授权，读写权限取交集
            BfieldAccess merged = bfieldRuntimeAccess.Current & evaluated.Current;
            if (merged == BfieldAccess.None)
            {
                return BfieldRuntimeAccess.None;
            }
            return new BfieldRuntimeAccess(merged, true);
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
            return new BentityRuntimeAccess(JoinBentity.CreateAll(runningContext, bentity), JoinBentity.CreateAll(runningContext, bentity), runningContext, BfieldRightUsage.Query);
        }

        #endregion
    }
}

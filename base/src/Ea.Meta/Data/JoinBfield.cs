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
using Ea.Data.Expressive;
using Ea.Expressive;

namespace Ea.Data
{
    /// <summary>
    /// 关系字段
    /// </summary>
    public sealed class JoinBfield<T> : IDesigningDisplayName where T : Bfield
    {
        private readonly JoinSequence joinSequence;
        private readonly T bfield;

        /// <summary>
        /// 关系字段
        /// </summary>
        /// <param name="joinSequence"></param>
        /// <param name="bfield"></param>
        public JoinBfield(JoinSequence joinSequence, T bfield)
        {
            ArgumentValidation.CheckNull(nameof(joinSequence), joinSequence);
            ArgumentValidation.CheckNull(nameof(bfield), bfield);
            this.joinSequence = joinSequence;
            this.bfield = bfield;
        }

        /// <summary>
        /// 关系序列
        /// </summary>
        public JoinSequence JoinSequence
        {
            get { return joinSequence; }
        }

        /// <summary>
        /// 字段
        /// </summary>
        public T Bfield
        {
            get { return bfield; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetDesigningDisplayName(IRunningContext runningContext)
        {
            if (JoinSequence.IsEmpty)
            {
                return Bfield.GetDesigningDisplayName(runningContext);
            }
            return String.Format("[{0}]{1}", JoinSequenceUtil.GetDisplayName(runningContext, joinSequence), Bfield.GetDesigningDisplayName(runningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return new VariableName(null, JoinSequence?.ToString(), Bfield.Name).FullName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinFieldBits"></param>
        public void AddTo(JoinFieldBits joinFieldBits)
        {
            ArgumentValidation.CheckNull(nameof(joinFieldBits), joinFieldBits);
            joinFieldBits.AddRange(joinSequence, bfield.EntityFields);
        }

        /// <summary>
        /// 关系字段
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="startEntityName"></param>
        /// <param name="joinBfieldName"></param>
        public static JoinBfield<T> Create(IRunningContext runningContext, string startEntityName, string joinBfieldName)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(startEntityName), startEntityName);
            ArgumentValidation.CheckEmpty(nameof(joinBfieldName), joinBfieldName);

            string joinPrefix, bfieldName;
            VariableName.SplitJoinField(joinBfieldName, out joinPrefix, out bfieldName);
            JoinSequence joinSequence = JoinSequence.Parse(runningContext, startEntityName, joinPrefix);
            return new JoinBfield<T>(joinSequence, runningContext.Service<IBentityService>().Get(joinSequence.EndEntity.Name).Get(bfieldName).As<T>());
        }
    }
}

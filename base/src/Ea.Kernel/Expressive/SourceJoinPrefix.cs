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

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SourceJoinPrefix
    {
        private readonly string sourcePrefix;
        private readonly string joinPrefix;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        public SourceJoinPrefix(string sourcePrefix, string joinPrefix)
        {
            this.sourcePrefix = sourcePrefix;
            this.joinPrefix = joinPrefix;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SourcePrefix
        {
            get { return sourcePrefix; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string JoinPrefix
        {
            get { return joinPrefix; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return VariableName.BuildVariablePrefix(SourcePrefix, JoinPrefix);
        }
    }
}

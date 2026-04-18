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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Filling;
using Ea.Xml;

namespace Ea.Data.Interactive
{
    /// <summary>
    /// 令牌分配交互计算
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("1ed39403-c88c-41a2-b50c-94eaecf3cc2b")] //0394d31e8cc8a241b50c94eaecf3cc2b
    public sealed class TokenAllocatingIntercomputation : AbstractBentityIntercomputation
    {
        IList<EntityField> affectedFields;

        /// <summary>
        /// 
        /// </summary>
        public override IEnumerable<EntityField> AffectedFields
        {
            get => affectedFields;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            affectedFields = new List<EntityField>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <param name="updatedFields"></param>
        /// <param name="fillingSettings"></param>
        protected override void ExecuteImpl(IRunningContext runningContext, Edata current, EntityFieldBits updatedFields, FillingSettings fillingSettings)
        {
            throw new NotImplementedException();
        }
    }
}

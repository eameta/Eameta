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

using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Field;
using Ea.Data.Spec;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 角色继承运行状态表规格：单行版本/锁记录
    /// </summary>
    [BentityDescription(TokenBfield = nameof(KeyBfieldName), UniqueBfields = new[] { nameof(KeyBfieldName) })]
    [XmlSerializable]
    [GuidAttribute("C1D2E3F4-5A6B-4C7D-8E9F-0A1B2C3D4E5F")]
    public sealed class RoleInheritStateBentitySpec : BentitySpec
    {
        /// <summary>
        /// 状态键
        /// </summary>
        public string KeyBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 状态键字段（固定值 RoleInherit）
        /// </summary>
        [TextBfieldDescription(64)]
        public TextBfield KeyBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 版本号
        /// </summary>
        public string VersionBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 版本号字段
        /// </summary>
        [Int64BfieldDescription]
        public Int64Bfield VersionBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 锁持有者
        /// </summary>
        public string LockOwnerBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 锁持有者字段
        /// </summary>
        [TextBfieldDescription(100)]
        public TextBfield LockOwnerBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 锁定时间
        /// </summary>
        public string LockTimeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 锁定时间字段
        /// </summary>
        [DateTimeOffsetHighBfieldDescription]
        public DateTimeOffsetHighBfield LockTimeBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 更新时间
        /// </summary>
        public string UpdatedTimeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 更新时间字段
        /// </summary>
        [DateTimeOffsetHighBfieldDescription]
        public DateTimeOffsetHighBfield UpdatedTimeBfield
        {
            get;
            private set;
        }
    }
}

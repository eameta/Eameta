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
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Field;
using Ea.Xml;

namespace Ea.Authentication
{
    /// <summary>
    /// 会话表规格基类
    /// </summary>
    public abstract class AbstractIdentityBentitySpec : BentitySpec
    {
        /// <summary>
        /// 
        /// </summary>
        public string ClientKeyBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(100)]
        public TextBfield ClientKeyBfield
        {
            get;
            protected set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string LoginableBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [SiciteBfieldDescription(typeof(LoginableBentitySpec))]
        public SiciteBfield LoginableBfield
        {
            get;
            protected set;
        }

        /// <summary>
        /// 登录名（加速缓存，减少查询Loginable）
        /// </summary>
        public string LoginNameBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(30)]
        public TextBfield LoginNameBfield
        {
            get;
            protected set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string UserBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [BiciteBfieldDescription(UserEntityTag.NAME, IsEmptiable = true)]
        public BiciteBfield UserBfield
        {
            get;
            protected set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string IpBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(IpBfield.MAX_LENGTH)]
        public IpBfield IpBfield
        {
            get;
            protected set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string LoginAtBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [DateTimeBfieldDescription(DateTimePrecise.Second)]
        public DateTimeBfield LoginAtBfield
        {
            get;
            protected set;
        }

        /// <summary>
        /// 活动时间
        /// </summary>
        public string ActiveAtBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 活动时间
        /// </summary>
        [XmlIgnore]
        [DateTimeBfieldDescription(DateTimePrecise.Second)]
        public DateTimeBfield ActiveAtBfield
        {
            get;
            protected set;
        }

        /// <summary>
        /// 有效时间
        /// </summary>
        public string ValidTimeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 有效时间
        /// </summary>
        [XmlIgnore]
        [DateTimeBfieldDescription(DateTimePrecise.Second)]
        public DateTimeBfield ValidTimeBfield
        {
            get;
            protected set;
        }
    }
}

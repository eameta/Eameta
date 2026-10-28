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
        #region 登录账号

        /// <summary>
        /// 登录账号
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

        #endregion

        #region 登录名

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

        #endregion

        #region 用户

        /// <summary>
        /// 用户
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

        #endregion

        #region 客户端

        /// <summary>
        /// 客户端类型
        /// </summary>
        public string ClientKeyBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 客户端类型
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(30)]
        public ClientBfield ClientKeyBfield
        {
            get;
            protected set;
        }

        /// <summary>
        /// 客户端细节
        /// </summary>
        public string ClientDetailBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 客户端细节
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(200)]
        public TextBfield ClientDetailBfield
        {
            get;
            protected set;
        }

        #endregion

        #region 补充标识

        /// <summary>
        /// 补充标识
        /// </summary>
        public string AppendixKeyBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(64)]
        public TextBfield AppendixKeyBfield
        {
            get;
            protected set;
        }

        #endregion

        #region 已身份认证

        /// <summary>
        /// 已身份认证
        /// </summary>
        public string IsAuthenticatedBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 已身份认证
        /// </summary>
        [XmlIgnore]
        [BooleanBfieldDescription]
        public BooleanBfield IsAuthenticatedBfield
        {
            get;
            protected set;
        }

        #endregion

        #region IP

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

        #endregion

        #region 本机

        /// <summary>
        /// 本机
        /// </summary>
        public string IsLocalBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 本机
        /// </summary>
        [XmlIgnore]
        [BooleanBfieldDescription]
        public BooleanBfield IsLocalBfield
        {
            get;
            protected set;
        }

        #endregion

        #region 登录时间

        /// <summary>
        /// 登录时间
        /// </summary>
        public string LoginAtBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 登录时间
        /// </summary>
        [XmlIgnore]
        [DateTimeOffsetHighBfieldDescription(InitialUsualValue = FieldUsualValue.Max)]
        public DateTimeOffsetHighBfield LoginAtBfield
        {
            get;
            protected set;
        }

        #endregion

        #region 活动时间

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
        [DateTimeOffsetHighBfieldDescription(InitialUsualValue = FieldUsualValue.Min)]
        public DateTimeOffsetHighBfield ActiveAtBfield
        {
            get;
            protected set;
        }

        #endregion

        #region 有效时间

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
        [DateTimeOffsetHighBfieldDescription(InitialUsualValue = FieldUsualValue.Min)]
        public DateTimeOffsetHighBfield ValidTimeBfield
        {
            get;
            protected set;
        }

        #endregion
    }
}

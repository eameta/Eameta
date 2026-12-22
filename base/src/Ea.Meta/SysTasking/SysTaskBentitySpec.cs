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
using Ea.Data;
using Ea.Data.Field;
using Ea.Data.Spec;
using Ea.Logging;
using Ea.Xml;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Ea.SysTasking
{
    /// <summary>
    /// 系统任务表规格
    /// </summary>
    [AuditIgnoreAttribute]
    [BentityDescription(TokenBfield = nameof(CommentBfieldName))]
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("3adba003-2d32-438b-af51-11c6be831e1d")] //03a0db3a322d8b43af5111c6be831e1d
    public sealed class SysTaskBentitySpec : BentitySpec
    {
        /// <summary>
        /// 超时阈值（分钟数）
        /// </summary>
        public const int TIMEOUT_THREAHOLD = 5;

        #region 备注

        /// <summary>
        /// 备注字段
        /// </summary>
        public string CommentBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 备注字段
        /// </summary>
        [TextBfieldDescription(100)]
        public TextBfield CommentBfield
        {
            get;
            private set;
        }

        #endregion

        #region 预定义行为

        /// <summary>
        /// 预定义行为字段
        /// </summary>
        public string BehaviorBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 预定义行为字段（与任务类型二选一：有任务类型时按处理器执行，此字段可为空）
        /// </summary>
        [XmlIgnore]
        [FieldBfieldDescription(IsEmptiable = true)]
        public PredefinedBehaviorBfield BehaviorBfield
        {
            get;
            private set;
        }

        #endregion

        #region 任务类型

        /// <summary>
        /// 任务类型字段
        /// </summary>
        public string TypeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 任务类型字段（系统内部任务的处理器类型标识，与预定义行为二选一）
        /// </summary>
        [FieldBfieldDescription(IsEmptiable = true)]
        public CombBfield TypeBfield
        {
            get;
            private set;
        }

        #endregion

        #region 载荷

        /// <summary>
        /// 载荷
        /// </summary>
        public string PayloadBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 载荷字段
        /// </summary>
        [TextBfieldDescription(Int32.MaxValue)]
        public LongTextBfield PayloadBfield
        {
            get;
            private set;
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
        /// 用户
        /// </summary>
        [XmlIgnore]
        [BiciteBfieldDescription(UserEntityTag.NAME, DeletingMode = CiteDeletingMode.Cascading)]
        public BiciteBfield UserBfield
        {
            get;
            private set;
        }

        #endregion

        #region 状态

        /// <summary>
        /// 状态字段
        /// </summary>
        public string StatusBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 状态字段
        /// </summary>
        [EnumBfieldDescription(typeof(SysTaskStatus), InitialValue = "0", IsEmptiable = true)]
        public EnumBfield StatusBfield
        {
            get;
            private set;
        }

        #endregion

        #region 已重试次数

        /// <summary>
        /// 已重试次数字段
        /// </summary>
        public string RetryCountBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 已重试次数字段
        /// </summary>
        public Int32Bfield RetryCountBfield
        {
            get;
            private set;
        }

        #endregion

        #region 最大重试次数

        /// <summary>
        /// 最大重试次数字段
        /// </summary>
        public string MaxRetryCountBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 最大重试次数字段
        /// </summary>
        public Int32Bfield MaxRetryCountBfield
        {
            get;
            private set;
        }

        #endregion

        #region 创建时间

        /// <summary>
        /// 创建时间
        /// </summary>
        public string CreatedTimeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 创建时间字段
        /// </summary>
        [DateTimeOffsetHighBfieldDescription(InitialUsualValue = FieldUsualValue.Max)]
        public DateTimeOffsetHighBfield CreatedTimeBfield
        {
            get;
            private set;
        }

        #endregion

        #region 下次可执行时间

        /// <summary>
        /// 下次可执行时间
        /// </summary>
        public string NextRunTimeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 下次可执行时间字段（默认为最大值，即默认无下次执行时间）
        /// </summary>
        [DateTimeOffsetHighBfieldDescription(InitialUsualValue = FieldUsualValue.Max)]
        public DateTimeOffsetHighBfield NextRunTimeBfield
        {
            get;
            private set;
        }

        #endregion

        #region 锁定时间（抢占时设置）

        /// <summary>
        /// 锁定时间（抢占时设置）
        /// </summary>
        public string LockTimeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 锁定时间（抢占时设置）字段（默认为最小值，即默认不锁定）
        /// </summary>
        [DateTimeOffsetHighBfieldDescription(InitialUsualValue = FieldUsualValue.Min)]
        public DateTimeOffsetHighBfield LockTimeBfield
        {
            get;
            private set;
        }

        #endregion

        #region 最后心跳时间（长任务续约用）

        /// <summary>
        /// 最后心跳时间（长任务续约用）
        /// </summary>
        public string HeartbeatTimeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 最后心跳时间（长任务续约用）字段（默认为最小值，即默认无心跳）
        /// </summary>
        [DateTimeOffsetHighBfieldDescription(InitialUsualValue = FieldUsualValue.Min)]
        public DateTimeOffsetHighBfield HeartbeatTimeBfield
        {
            get;
            private set;
        }

        #endregion

        #region 完成时间

        /// <summary>
        /// 完成时间
        /// </summary>
        public string FinishTimeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 完成时间字段（默认为最大值，即默认没有完成）
        /// </summary>
        [DateTimeOffsetHighBfieldDescription(InitialUsualValue = FieldUsualValue.Max)]
        public DateTimeOffsetHighBfield FinishTimeBfield
        {
            get;
            private set;
        }

        #endregion

        #region 错误内容

        /// <summary>
        /// 错误内容字段
        /// </summary>
        public string ErrorMsgBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 错误内容字段
        /// </summary>
        [TextBfieldDescription(Int32.MaxValue)]
        public LongTextBfield ErrorMsgBfield
        {
            get;
            private set;
        }

        #endregion
    }
}

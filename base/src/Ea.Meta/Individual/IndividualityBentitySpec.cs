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
using System.Reflection;
using System.Runtime.InteropServices;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Field;
using Ea.Data.Primitive;
using Ea.Globalization;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Individual
{
    /// <summary>
    /// 
    /// </summary>
    [MetaModelRequires(typeof(Bentity), typeof(Entity))]
    [XmlSerializable]
    [GuidAttribute("e5448e03-748b-41c0-947b-5b9097521cdf")] //038e44e58b74c041947b5b9097521cdf
    public sealed class IndividualityBentitySpec : BentitySpec
    {
        private string typeIdBfieldName;
        private string targetBfieldName;
        private string userBfieldName;
        private string contentBfieldName;

        private CombBfield typeIdBfield;
        private TextBfield targetBfield;
        private BiciteBfield userBfield;
        private LongTextBfield contentBfield;

        /// <summary>
        /// 类型标识字段
        /// </summary>
        public string TypeIdBfieldName
        {
            get { return typeIdBfieldName; }
            set { typeIdBfieldName = value; }
        }

        /// <summary>
        /// 类型标识字段
        /// </summary>
        public CombBfield TypeIdBfield
        {
            get { return typeIdBfield; }
            private set { typeIdBfield = value; }
        }

        /// <summary>
        /// 目标字段
        /// </summary>
        public string TargetBfieldName
        {
            get { return targetBfieldName; }
            set { targetBfieldName = value; }
        }

        /// <summary>
        /// 目标字段（长度综合考虑了元模型路径的长度）
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(800)]
        public TextBfield TargetBfield
        {
            get { return targetBfield; }
            private set { targetBfield = value; }
        }

        /// <summary>
        /// 用户字段
        /// </summary>
        public string UserBfieldName
        {
            get { return userBfieldName; }
            set { userBfieldName = value; }
        }

        /// <summary>
        /// 用户字段
        /// </summary>
        [XmlIgnore]
        [BiciteBfieldDescription(UserEntityTag.NAME, DeletingMode = CiteDeletingMode.Cascading, IsEmptiable = true)]
        public BiciteBfield UserBfield
        {
            get { return userBfield; }
            private set { userBfield = value; }
        }

        /// <summary>
        /// 内容字段
        /// </summary>
        public string ContentBfieldName
        {
            get { return contentBfieldName; }
            set { contentBfieldName = value; }
        }

        /// <summary>
        /// 内容字段
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(9999999)]
        public LongTextBfield ContentBfield
        {
            get { return contentBfield; }
            private set { contentBfield = value; }
        }
    }
}


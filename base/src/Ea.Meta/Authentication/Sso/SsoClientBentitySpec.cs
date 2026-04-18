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
using Ea.Properties;
using Ea.Security;
using Ea.Xml;

namespace Ea.Authentication.Sso
{
    /// <summary>
    /// 单点登录客户端规格
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("343c9303-dfa6-41b7-a991-6b028c18f66e")] //03933c34a6dfb741a9916b028c18f66e
    public sealed class SsoClientBentitySpec : BentitySpec
    {
        /// <summary>
        /// 
        /// </summary>
        public string NameBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(60)]
        public TextBfield NameBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SignKeyBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(64)]
        public TextBfield SignKeyBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SignTypeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [EnumBfieldDescription(typeof(HashType))]
        public EnumBfield SignTypeBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SecretKeyBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(64)]
        public TextBfield SecretKeyBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DisabledBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [BooleanBfieldDescription]
        public BooleanBfield DisabledBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 用于侦听变化
        /// </summary>
        [XmlIgnore]
        public EntityFieldBits FieldBits
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (Bentity != null)
            {
                FieldBits = new EntityFieldBits(Bentity.Entity);
                FieldBits.Or(NameBfield.EntityFieldBits);
                FieldBits.Or(SignKeyBfield.EntityFieldBits);
                FieldBits.Or(SignTypeBfield.EntityFieldBits);
                FieldBits.Or(SecretKeyBfield.EntityFieldBits);
                FieldBits.Or(DisabledBfield.EntityFieldBits);
                FieldBits = FieldBits.AsReadOnly();
            }
        }
    }
}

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
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Field;
using Ea.Data.Spec;
using Ea.Xml;

namespace Ea.Authentication
{
    /// <summary>
    /// 可登录用户（登录账号）规格说明
    /// </summary>
    [BentityDescription(TokenBfield = nameof(LoginNameBfieldName),
        UniqueBfields = new string[] { nameof(UserBfieldName)})]
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("95576d03-5367-40a1-a61b-0ce44ad24a0e")] //036d57956753a140a61b0ce44ad24a0e
    public sealed class LoginableBentitySpec: BentitySpec
    {
        /// <summary>
        /// 默认预处理盐
        /// </summary>
        const string PRETREAT_SALT = "20120507@EAMETA.com";

        /// <summary>
        /// 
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
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PasswordBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [PasswordBfieldDescription(200, EncryptionType = typeof(DefaultPasswordEncryption))]
        public PasswordBfield PasswordBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PasswordTimeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [DateTimeOffsetHighBfieldDescription(InitialUsualValue = FieldUsualValue.Max)]
        public DateTimeOffsetHighBfield PasswordTimeBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 密码预处理盐值（要求Ascii字符，长度16位以上）
        /// </summary>
        [XmlIgnoreValue(PRETREAT_SALT)]
        public string PasswordPretreatSalt
        {
            get;
            set;
        } = PRETREAT_SALT;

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
        [XmlIgnore]
        [BiciteBfieldDescription(UserEntityTag.NAME, DeletingMode = CiteDeletingMode.Cascading)]
        public BiciteBfield UserBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SsoIdBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [TextBfieldDescription(64)]
        public TextBfield SsoIdBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string ApiKeyBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        [FieldBfieldDescription(IsEmptiable = true)]
        public CombBfield ApiKeyBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override bool IsValid()
        {
            return base.IsValid()
                && !string.IsNullOrEmpty(PasswordPretreatSalt) && PasswordPretreatSalt.Length >= 16 && PasswordPretreatSalt.All(chr => char.IsAscii(chr));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="loginableId"></param>
        /// <param name="loginName"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, Comb loginableId, out string loginName)
        {
            Edata data;
            if (Inquiry.TryGet(runningContext, EntityName, loginableId, out data))
            {
                loginName = data.GetString(LoginNameBfield.EntityFieldName);
                return true;
            }

            loginName = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="loginableId"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, Comb loginableId, out Edata data)
        {
            return Inquiry.TryGet(runningContext, EntityName, loginableId, out data);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userKey"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, DataKey userKey, out Edata data)
        {
            data = Inquiry.First(runningContext, EntityName, UserBfield.EntityBicite.BuildEq(userKey));
            return data != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="apiKey"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool TryGetApiKey(IRunningContext runningContext, Comb apiKey, out Edata data)
        {
            data = Inquiry.First(runningContext, EntityName, ApiKeyBfield.EntityField.BuildEq(apiKey));
            return data != null;
        }

        /// <summary>
        /// 创建首个设计者账号
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="loginName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public Comb CreateFirstDesigner(IRunningContext runningContext, string loginName, string password)
        {
            Edata data = Bentity.CreateNew(runningContext);
            data[LoginNameBfield.EntityFieldName] = loginName;
            data[PasswordBfield.EntityFieldName] = PasswordBfield.EncryptPretreated(runningContext, data, PasswordBfield.Pretreat(runningContext, password));
            data[PasswordTimeBfield.EntityFieldName] = DateTimeUtil.Now();
            runningContext.Actuator<IDao>().Save(data);
            return data.Id;
        }
    }
}

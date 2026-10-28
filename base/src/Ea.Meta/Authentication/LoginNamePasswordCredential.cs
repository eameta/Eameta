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
using Ea.Data;
using Ea.Expressive;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Authentication
{
    /// <summary>
    /// 登录名密码身份证书
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("94d77403-e638-464e-a42e-2b678df33a2d")] //0374d79438e64e46a42e2b678df33a2d
    public sealed class LoginNamePasswordCredential: AbstractPrimaryCredential
    {
        /// <summary>
        /// 登录名
        /// </summary>
        public string LoginName { get; set; }

        /// <summary>
        /// 预处理后的密码
        /// </summary>
        public string PretreatedPassword { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ClientKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override AuthenticatingResult Authenticate(IRunningContext runningContext)
        {
            LoginableBentitySpec loginableBentitySpec = BentitySpec.Get<LoginableBentitySpec>(runningContext);

            Edata loginable = runningContext.Actuator<IDao>().CreateCriteria(loginableBentitySpec.EntityName)
                .Add(VariableExpression.Eq(loginableBentitySpec.LoginNameBfield.EntityFieldName, LoginName))
                .UniqueResult();

            // 登录账号不存在
            if (loginable == null)
            {
                return AuthenticatingResult.CreateFailure(Resources.TypeRes_Ea_Authentication_LoginNamePasswordCredential_NotFoundLoginable);
            }

            // 密码不匹配
            if (!loginableBentitySpec.PasswordBfield.VerifyPretreated(runningContext, loginable, PretreatedPassword))
            {
                return AuthenticatingResult.CreateFailure(Resources.TypeRes_Ea_Authentication_LoginNamePasswordCredential_VerfiyPasswordFail);
            }

            return AuthenticatingResult.CreateSuccess(loginable.Id,
                loginable.GetString(loginableBentitySpec.LoginNameBfield.EntityFieldName),
                loginable.GetDataKey(loginableBentitySpec.UserBfield.EntityBicite),
                ClientKey);
        }
    }
}

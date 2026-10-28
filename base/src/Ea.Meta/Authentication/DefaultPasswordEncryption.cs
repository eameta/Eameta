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
using Ea.Security;
using Ea.Xml;

namespace Ea.Authentication
{
    /// <summary>
    /// 默认的密码加密器
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("93d77403-3bc4-4bbc-a5f3-a7dc24061621")] //0374d793c43bbc4ba5f3a7dc24061621
    public sealed class DefaultPasswordEncryption : AbstractPasswordEncryption
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string GetPretreatSalt(IRunningContext runningContext)
        {
            return BentitySpec.Get<LoginableBentitySpec>(runningContext).PasswordPretreatSalt;
        }

        /// <summary>
        /// 预处理密码。
        /// 用于WEB或单片机等加密强度有限的情况，进行简单的预处理加密，避免明文传输密码。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        /// <param name="password"></param>
        protected override string Pretreat(IRunningContext runningContext, string password)
        {
            string saltedPassword = password + GetPretreatSalt(runningContext);
            return HashUtil.Compute(HashType.Md5, BinaryFormatType.Hex, saltedPassword, Encoding.ASCII);
        }

        /// <summary>
        /// 加密密码
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pretreatedPassword"></param>
        /// <param name="salt"></param>
        /// <returns></returns>
        protected override string EncryptPretreated(IRunningContext runningContext, string pretreatedPassword, string salt)
        {
            return HashUtil.Compute(HashType.Sha1, BinaryFormatType.Base32Zero, HashUtil.Compute(HashType.Sm3, BinaryFormatType.ZBase32, pretreatedPassword + salt) + salt);
        }
    }
}

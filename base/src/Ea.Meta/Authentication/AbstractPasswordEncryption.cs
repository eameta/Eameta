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
using System.Text;

namespace Ea.Authentication
{
    /// <summary>
    /// 密码加密器基类
    /// </summary>
    public abstract class AbstractPasswordEncryption: IPasswordEncryption
    {
        /// <summary>
        /// 获取用于预处理密码的盐值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        string IPasswordEncryption.GetPretreatSalt(IRunningContext runningContext)
        {
            return GetPretreatSalt(runningContext);
        }

        /// <summary>
        /// 获取用于预处理密码的盐值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected abstract string GetPretreatSalt(IRunningContext runningContext);

        /// <summary>
        /// 预处理密码。
        /// 用于WEB或单片机等加密强度有限的情况，进行简单的预处理加密，避免明文传输密码。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        string IPasswordEncryption.Pretreat(IRunningContext runningContext, string password)
        {
            ArgumentValidation.CheckNull(nameof(password), password);
            return Pretreat(runningContext, password);
        }

        /// <summary>
        /// 预处理密码。
        /// 用于WEB或单片机等加密强度有限的情况，进行简单的预处理加密，避免明文传输密码。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        protected abstract string Pretreat(IRunningContext runningContext, string password);

        /// <summary>
        /// 加密密码
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pretreatedPassword">已预处理加密后的密码</param>
        /// <param name="salt">密码盐，提高加密强度，防止穷举</param>
        /// <returns></returns>
        string IPasswordEncryption.EncryptPretreated(IRunningContext runningContext, string pretreatedPassword, string salt)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(pretreatedPassword), pretreatedPassword);
            ArgumentValidation.CheckNull(nameof(salt), salt);
            return EncryptPretreated(runningContext, pretreatedPassword, salt);
        }

        /// <summary>
        /// 加密密码
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="pretreatedPassword">已预处理加密后的密码</param>
        /// <param name="salt">密码盐，提高加密强度，防止穷举</param>
        /// <returns></returns>
        protected abstract string EncryptPretreated(IRunningContext runningContext, string pretreatedPassword, string salt);
    }
}

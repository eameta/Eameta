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
using Ea.Authentication;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 密码字段
    /// </summary>
    [Bfield(BfieldCategory.Other)]
    [XmlSerializable]
    [GuidAttribute("9ad77403-0b0a-429a-8067-69506c1d716e")] //0374d79a0a0b9a42806769506c1d716e
    public sealed class PasswordBfield : AbstractTextBfield
    {
        /// <summary>
        /// 加密器类型
        /// </summary>
        public Type EncryptionType { get; set; }

        /// <summary>
        /// 密码加密器
        /// </summary>
        public IPasswordEncryption Encryption { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        public override void Initialize(IRunningContext runningContext, BentityConfigurator configurator)
        {
            base.Initialize(runningContext, configurator);
            Encryption = EncryptionType == null ? new DefaultPasswordEncryption() : runningContext.Kernel.CreateInstance<IPasswordEncryption>(EncryptionType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <param name="formatString"></param>
        /// <returns></returns>
        protected override string InnerFormat(IRunningContext runningContext, object value, string formatString)
        {
            return "<密文>";
        }

        /// <summary>
        /// 获取用于服务器端加密的盐
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public string GetSalt(Edata data)
        {
            ArgumentValidation.CheckNull(nameof(data), data);
            // 根据数据主键值计算出密码盐，这里将主键值中的日期时间规整处理，
            // 以避免结存数据导致的数据主键值中的日期时间变化，最终影响密码的情况。
            return Plain.Serialize(data.Id.ChangeDateTime(DateTime.MinValue));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public string Pretreat(IRunningContext runningContext, string password)
        {
            return Encryption.Pretreat(runningContext, password);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public string EncryptPretreated(IRunningContext runningContext, Edata data, string pretreatedPassword)
        {
            return Encryption.EncryptPretreated(runningContext, pretreatedPassword, GetSalt(data));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="pretreatedPassword"></param>
        /// <returns></returns>
        public bool VerifyPretreated(IRunningContext runningContext, Edata data, string pretreatedPassword)
        {
            return EncryptPretreated(runningContext, data, pretreatedPassword) == data.GetString(EntityFieldName);
        }
    }
}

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
            return HashUtil.Compute(saltedPassword, Encoding.ASCII, HashType.Md5, BinaryFormatType.Hex);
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
            return HashUtil.Compute(HashUtil.Compute(pretreatedPassword + salt, HashType.Sm3, BinaryFormatType.ZBase32) + salt, HashType.Sha1, BinaryFormatType.Base32Zero);
        }
    }
}

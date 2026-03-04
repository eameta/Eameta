using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Data.Listening;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    sealed class PasswordEncryptionAddingTrigger : AbstractPasswordEncryptionTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        public PasswordEncryptionAddingTrigger(PasswordBfield bfield)
            : base(Plain.DeserializeComb("0374d69729c1674f9fe6e9f3ac16b0d9").Xor(bfield.Id), bfield, DataStatus.New)
        {
        }
    }
}

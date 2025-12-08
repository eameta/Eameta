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
    sealed class PasswordEncryptionModifyingTrigger : AbstractPasswordEncryptionTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        public PasswordEncryptionModifyingTrigger(PasswordBfield bfield)
            : base(Plain.DeserializeComb("0374d64272c7bf48a118149b825ee138").Xor(bfield.Id), bfield, DataStatus.Existing)
        {
        }
    }
}

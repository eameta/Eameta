using System;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BfieldClientOptions
    {
        private int entitySn;
        private Comb bfieldId;

        /// <summary>
        /// 
        /// </summary>
        public int EntitySn
        {
            get { return entitySn; }
            set { entitySn = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb BfieldId
        {
            get { return bfieldId; }
            set { bfieldId = value; }
        }
    }
}

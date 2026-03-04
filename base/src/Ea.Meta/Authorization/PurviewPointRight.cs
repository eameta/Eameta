using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authorization.Data;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("dad67403-d5e7-4855-98da-d36a6f5c7f93")] //0374d6dae7d5554898dad36a6f5c7f93
    public sealed class PurviewPointRight: RightItemExtensiveRight
    {
        private PurviewPointOperationRightCollection operations;

        /// <summary>
        /// 
        /// </summary>
        public PurviewPointRight()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="purviewPointId"></param>
        public PurviewPointRight(Comb purviewPointId): base(purviewPointId)
        {
        }

        /// <summary>
        /// 操作权限集合
        /// </summary>
        public PurviewPointOperationRightCollection Operations
        {
            get { return operations ??= new PurviewPointOperationRightCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool IsAllTrue()
        {
            if (!Value)
            {
                return false;
            }

            foreach(PurviewPointOperationRight operationRight in Operations)
            {
                if (!operationRight.Value)
                {
                    return false;
                }
            }
            return true;
        }
    }
}

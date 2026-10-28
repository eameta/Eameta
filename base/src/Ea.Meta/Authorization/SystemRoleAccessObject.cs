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

using Ea.Data;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SystemRoleAccessObject
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly SystemRoleBentitySpec spec;
        private readonly Dictionary<SystemRoles, Comb> enumIdMap;
        private readonly Dictionary<Comb, SystemRoles> idEnumMap;

        private readonly Dictionary<int, Comb> entitySn2IdMap;
        private readonly Dictionary<Comb, int> id2EntitySnMap;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="spec"></param>
        /// <param name="systemRoleDataList"></param>
        internal SystemRoleAccessObject(SystemRoleBentitySpec spec, ICollection<Edata> systemRoleDataList)
        {
            this.spec = spec;
            enumIdMap = new Dictionary<SystemRoles, Comb>();
            idEnumMap = new Dictionary<Comb, SystemRoles>();
            entitySn2IdMap = new Dictionary<int, Comb>();
            id2EntitySnMap = new Dictionary<Comb, int>();
            foreach(Edata systemRoleData in systemRoleDataList)
            {
                SystemRoles systemRole = systemRoleData.GetEnum<SystemRoles>(spec.EnumBfield.EntityFieldName);
                if (systemRole > 0)
                {
                    enumIdMap.Add(systemRole, systemRoleData.Id);
                    idEnumMap.Add(systemRoleData.Id, systemRole);
                }
                else
                {
                    int entitySn = systemRoleData.GetInt32(spec.EntitySnBfield.EntityFieldName);
                    if (entitySn > 0)
                    {
                        entitySn2IdMap.Add(entitySn, systemRoleData.Id);
                        id2EntitySnMap.Add(systemRoleData.Id, entitySn);
                    }
                    else
                    {
                        Logger.WarnFormat("Invalid system role: Id = {0}.", systemRoleData.Id);
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="systemRoles"></param>
        /// <returns></returns>
        public bool TryGet(DataKey dataKey, out SystemRoles systemRoles)
        {
            if (dataKey.EntitySn != spec.Bentity.Entity.Sn)
            {
                systemRoles = SystemRoles.None;
                return false;
            }

            return idEnumMap.TryGetValue(dataKey.Id, out systemRoles);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataKey"></param>
        /// <param name="sn"></param>
        /// <returns></returns>
        public bool TryGet(DataKey dataKey, out int sn)
        {
            if (dataKey.EntitySn != spec.Bentity.Entity.Sn)
            {
                sn = 0;
                return false;
            }

            return id2EntitySnMap.TryGetValue(dataKey.Id, out sn);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="systemRoles"></param>
        /// <returns></returns>
        public DataKey GetDataKey(SystemRoles systemRoles)
        {
            return new DataKey(spec.Bentity.Entity.Sn, enumIdMap[systemRoles]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entitySn"></param>
        /// <returns></returns>
        public DataKey GetDataKey(int entitySn)
        {
            return new DataKey(spec.Bentity.Entity.Sn, entitySn2IdMap[entitySn]);
        }
    }
}

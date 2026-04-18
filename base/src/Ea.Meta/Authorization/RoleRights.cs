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
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using Ea.Authorization.Data;
using Ea.Authorization.Field;
using Ea.Data;
using Ea.Operational;

namespace Ea.Authorization
{
    /// <summary>
    /// 角色权限合并
    /// </summary>
    public sealed class RoleRights : IRight
    {
        private readonly RightLayout layout;
        private readonly SystemRoles systemRoles;
        private readonly bool isAllRights;
        private readonly HashSet<DataKey> roleKeys;
        private readonly BitArray itemBits;
        private readonly BfieldPurviewTypes[] bfieldPurviewTypesArray;

        /// <summary>
        /// 角色权限合并
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="layout"></param>
        /// <param name="systemRoles"></param>
        /// <param name="roleRights"></param>
        internal RoleRights(IRunningContext runningContext, RightLayout layout, SystemRoles systemRoles, IEnumerable<RoleRight> roleRights)
        {
            this.layout = layout;
            this.systemRoles = systemRoles;
            isAllRights = (systemRoles & (SystemRoles.Administrators | SystemRoles.SuperAdministrators)) > 0;

            roleKeys = new HashSet<DataKey>();

            itemBits = new BitArray(layout.ItemCount);
            bfieldPurviewTypesArray = new BfieldPurviewTypes[layout.BfieldCount];
            foreach (RoleRight roleRight in roleRights)
            {
                roleKeys.Add(roleRight.RoleKey);

                BitArray roleBits = roleRight.InternalGetItemBits(layout);
                itemBits = itemBits.Or(roleBits);

                BfieldPurviewTypes[] roleBfields = roleRight.InternalGetBfieldPurviewTypesArray(layout);
                MergeTo(roleBfields, bfieldPurviewTypesArray);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="source"></param>
        /// <param name="target"></param>
        private static void MergeTo(BfieldPurviewTypes[] source, BfieldPurviewTypes[] target)
        {
            for (int i = 0; i < source.Length; i++)
            {
                target[i] = (target[i] | source[i]);
            }
        }

        /// <summary>
        /// 系统角色
        /// </summary>
        public SystemRoles SystemRoles
        {
            get { return systemRoles; }
        }

        /// <summary>
        /// 是否拥有全部权限
        /// </summary>
        public bool IsAllRights
        {
            get { return isAllRights; }
        }

        #region IRight 成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="itemId"></param>
        /// <returns></returns>
        bool IRight.Check(Comb itemId)
        {
            return Check(itemId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        BfieldPurviewTypes IRight.Check(string entityName, string fieldName)
        {
            if (string.IsNullOrEmpty(entityName) || string.IsNullOrEmpty(fieldName))
            {
                return BfieldPurviewTypes.None;
            }

            if (isAllRights)
            {
                return BfieldPurviewTypes.All;
            }
            else
            {
                if (layout.TryGetBfieldPosition(entityName, fieldName, out int position))
                {
                    return bfieldPurviewTypesArray[position];
                }
                return BfieldPurviewTypes.None;
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="itemId"></param>
        /// <returns></returns>
        public bool Check(Comb itemId)
        {
            if (isAllRights)
            {
                return true;
            }
            else
            {
                if (layout.TryGetItemPosition(itemId, out int position))
                {
                    return itemBits.Get(position);
                }
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="roleKey"></param>
        /// <returns></returns>
        public bool ContainsRole(DataKey roleKey)
        {
            return !isAllRights && roleKeys.Contains(roleKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public DataKey[] GetRoleKeys()
        {
            return roleKeys.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string Inspect(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder();
            foreach(ModuleGroup moduleGroup in runningContext.Service<IModuleGroupService>().Groups)
            {
                BuildInspect(runningContext, moduleGroup, builder);
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="moduleGroup"></param>
        /// <param name="builder"></param>
        private void BuildInspect(IRunningContext runningContext, ModuleGroup moduleGroup, StringBuilder builder)
        {
            builder.AppendLine(moduleGroup.DisplayName.Get(runningContext));
            foreach(Module module in moduleGroup.GetSortedModules(runningContext))
            {
                BuildInspect(runningContext, module, builder, 1);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="moduleGroup"></param>
        /// <param name="builder"></param>
        /// <param name="indent"></param>
        private void BuildInspect(IRunningContext runningContext, Module module, StringBuilder builder, int indent)
        {
            if (!Check(module.Id))
            {
                return;
            }

            builder.Append(new String(Formatter.SPACE_CHAR, indent * 4))
                .Append(module.DisplayName.Get(runningContext))
                .Append(new String(Formatter.SPACE_CHAR, indent * 4));

            bool firstLevelFirst = true;
            TreeDepthFirstEnumerator<PurviewPoint> enumerator = new(runningContext.Service<IPurviewPointService>().GetTreeByModule(module.Id));
            while (enumerator.MoveNext())
            {
                PurviewPoint purviewPoint = (PurviewPoint)enumerator.Current;
                if (!Check(purviewPoint.Id.IsEmpty ? purviewPoint.Module.Id : purviewPoint.Id))
                {
                    continue;
                }

                if (firstLevelFirst)
                {
                    firstLevelFirst = false;
                }
                else
                {
                    builder.Append(Formatter.COMMA_SPACE);
                }

                builder.Append(purviewPoint.GetDesigningDisplayName(runningContext));
            }

            foreach(Operation operation in runningContext.Service<IOperationService>().GetOperationsByModule(module.Id))
            {
                if (!operation.IsAuthorizable || !Check(operation.Id))
                {
                    continue;
                }

                if (firstLevelFirst)
                {
                    firstLevelFirst = false;
                }
                else
                {
                    builder.Append(Formatter.COMMA_SPACE);
                }
                builder.Append(operation.FullDisplayName.Get(runningContext));
            }

            builder.AppendLine();
        }
    }
}

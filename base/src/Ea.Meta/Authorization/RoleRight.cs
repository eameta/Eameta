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
using System.Runtime.InteropServices;
using Ea.Authorization.Data;
using Ea.Authorization.Field;
using Ea.Data;
using Ea.Operational;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 角色权限
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("bcd67403-f12c-4f92-a191-4bd902b5ee19")] //0374d6bc2cf1924fa1914bd902b5ee19
    public sealed class RoleRight: IXmlCloneable, IRight
    {
        private DataKey roleKey;
        private ModuleRightCollection modules;
        private bool isEmpty;

        /// <summary>
        /// 
        /// </summary>
        public RoleRight()
        {
        }

        /// <summary>
        /// 角色权限
        /// </summary>
        /// <param name="roleKey"></param>
        public RoleRight(DataKey roleKey)
        {
            this.roleKey = roleKey;
            isEmpty = true;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public bool IsEmpty
        {
            get { return isEmpty; }
        }

        /// <summary>
        /// 角色标识
        /// </summary>
        public DataKey RoleKey
        {
            get { return roleKey; }
            set { roleKey = value; }
        }

        /// <summary>
        /// 模块权限集
        /// </summary>
        public ModuleRightCollection Modules
        {
            get { return modules ??= new ModuleRightCollection(this); }
        }

        #region 确保权限节点生成（主要用于授权交互）

        /// <summary>
        /// 
        /// </summary>
        /// <param name="module"></param>
        /// <returns></returns>
        public ModuleRight EnsureModule(Module module)
        {
            ArgumentValidation.CheckNull(nameof(module), module);
            return EnsureModuleImpl(module);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="module"></param>
        /// <returns></returns>
        private ModuleRight EnsureModuleImpl(Module module)
        {
            ModuleRight moduleRight;
            if (!Modules.TryGet(module.Id, out moduleRight))
            {
                Modules.Add(moduleRight = new ModuleRight(module.Id));
            }
            return moduleRight;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operation"></param>
        /// <returns></returns>
        public OperationRight EnsureOperation(Operation operation)
        {
            ArgumentValidation.CheckNull(nameof(operation), operation);
            return EnsureOperationImpl(operation);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operation"></param>
        /// <returns></returns>
        private OperationRight EnsureOperationImpl(Operation operation)
        {
            ModuleRight moduleRight = EnsureModuleImpl(operation.Module);
            OperationRight moduleOperationRight;
            if (!moduleRight.Operations.TryGet(operation.Id, out moduleOperationRight))
            {
                moduleRight.Operations.Add(moduleOperationRight = new OperationRight(operation.Id));
            }
            return moduleOperationRight;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="purviewPoint"></param>
        /// <returns></returns>
        public PurviewPointRight EnsurePurviewPoint(PurviewPoint purviewPoint)
        {
            ArgumentValidation.CheckNull(nameof(purviewPoint), purviewPoint);
            return EnsurePurviewPointImpl(purviewPoint);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operation"></param>
        /// <returns></returns>
        private PurviewPointRight EnsurePurviewPointImpl(PurviewPoint purviewPoint)
        {
            ModuleRight moduleRight = EnsureModuleImpl(purviewPoint.Module);
            PurviewPointRight modulePurviewPointRight;
            if (!moduleRight.PurviewPoints.TryGet(purviewPoint.Id, out modulePurviewPointRight))
            {
                moduleRight.PurviewPoints.Add(modulePurviewPointRight = new PurviewPointRight(purviewPoint.Id));
            }
            return modulePurviewPointRight;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operation"></param>
        /// <returns></returns>
        public PurviewPointOperationRight EnsurePurviewPointOperation(Operation operation)
        {
            ArgumentValidation.CheckNull(nameof(operation), operation);
            return EnsurePurviewPointOperationImpl(operation);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operation"></param>
        /// <returns></returns>
        private PurviewPointOperationRight EnsurePurviewPointOperationImpl(Operation operation)
        {
            PurviewPointRight modulePurviewPointRight = EnsurePurviewPointImpl(operation.PurviewPoint);
            PurviewPointOperationRight result;
            if (!modulePurviewPointRight.Operations.TryGet(operation.Id, out result))
            {
                modulePurviewPointRight.Operations.Add(result = new PurviewPointOperationRight(operation.Id));
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public BfieldPurviewValue EnsureBfieldPurivewValue(Bfield bfield)
        {
            ArgumentValidation.CheckNull(nameof(bfield), bfield);

            ModuleRight moduleRight = EnsureModuleImpl(bfield.Parent.Module);
            BentityPurviewValue bentityPurviewValue;
            if (!moduleRight.BentityPurviews.TryGet(bfield.Parent.EntityName, out bentityPurviewValue))
            {
                moduleRight.BentityPurviews.Add(bentityPurviewValue = new BentityPurviewValue(bfield.Parent.EntityName));
            }
            BfieldPurviewValue bfieldPurviewValue;
            if (!bentityPurviewValue.Fields.TryGet(bfield.Name, out bfieldPurviewValue))
            {
                bentityPurviewValue.Fields.Add(bfieldPurviewValue = new BfieldPurviewValue(bfield.Name));
            }
            return bfieldPurviewValue;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="layout"></param>
        /// <returns></returns>
        internal BitArray InternalGetItemBits(RightLayout layout)
        {
            BitArray bits = new BitArray(layout.ItemCount);
            foreach(ModuleRight moduleRight in Modules)
            {
                moduleRight.InternalSetItemBits(layout, bits);
            }
            return bits;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="layout"></param>
        /// <returns></returns>
        internal BfieldPurviewTypes[] InternalGetBfieldPurviewTypesArray(RightLayout layout)
        {
            BfieldPurviewTypes[] array = new BfieldPurviewTypes[layout.BfieldCount];
            foreach (ModuleRight moduleRight in Modules)
            {
                moduleRight.InternalSetBfieldPurviewTypesArray(layout, array);
            }
            return array;
        }

        #region IRight 成员

        /// <summary>
        /// 
        /// </summary>
        /// <param name="itemId"></param>
        /// <returns></returns>
        bool IRight.Check(Comb itemId)
        {
            foreach (ModuleRight moduleRight in Modules)
            {
                if (itemId == moduleRight.ModuleId)
                {
                    return moduleRight.Value;
                }
                if (moduleRight.PurviewPoints.TryGet(itemId, out var ppr))
                {
                    return ppr.Value;
                }
                if (moduleRight.Operations.TryGet(itemId, out var operationRight))
                {
                    return operationRight.Value;
                }
            }
            return false;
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

            foreach (ModuleRight moduleRight in Modules)
            {
                if (moduleRight.BentityPurviews.TryGet(entityName, out BentityPurviewValue bpv))
                {
                    if (bpv.Fields.TryGet(fieldName, out BfieldPurviewValue bfieldPurviewValue))
                    {
                        return bfieldPurviewValue.Types;
                    }
                }
            }

            return BfieldPurviewTypes.None;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="cloner"></param>
        /// <param name="source"></param>
        void IXmlCloneable.Clone(Kernel kernel, XmlCloner cloner, object source)
        {
            isEmpty = ((RoleRight) source).isEmpty;
        }

        #region 静态帮助方法

        /// <summary>
        /// 尝试获取角色的权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="roleKey"></param>
        /// <param name="roleRight"></param>
        /// <returns></returns>
        public static bool TryGet(IRunningContext runningContext, DataKey roleKey, out RoleRight roleRight)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}

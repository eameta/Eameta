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
using Ea.Authorization.Field;
using Ea.Operational;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 模块权限
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("bdd67403-7831-4913-9ac0-ec5d3b9c8816")] //0374d6bd317813499ac0ec5d3b9c8816
    public sealed class ModuleRight
    {
        private PurviewPointRightCollection purviewPoints;
        private OperationRightCollection operations;
        private BentityPurviewValueCollection bentityPurviews;

        private ModuleRightCollection container;

        /// <summary>
        /// 
        /// </summary>
        public ModuleRight()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moduleId"></param>
        public ModuleRight(Comb moduleId)
        {
            ModuleId = moduleId;
        }

        /// <summary>
        /// 模块标识
        /// </summary>
        public Comb ModuleId
        {
            get;
            set;
        }

        /// <summary>
        /// 权限值
        /// </summary>
        public bool Value
        {
            get;
            set;
        }

        /// <summary>
        /// 权限点权限集合
        /// </summary>
        public PurviewPointRightCollection PurviewPoints
        {
            get { return purviewPoints ??= new PurviewPointRightCollection(this); }
        }

        /// <summary>
        /// 操作权限集合
        /// </summary>
        public OperationRightCollection Operations
        {
            get { return operations ??= new OperationRightCollection(this); }
        }

        /// <summary>
        /// 表字段权限（采用与权限点不同的方式）
        /// </summary>
        public BentityPurviewValueCollection BentityPurviews
        {
            get { return bentityPurviews ??= new BentityPurviewValueCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        internal ModuleRightCollection Container
        {
            private get { return container; }
            set { container = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public RoleRight RoleRight
        {
            get { return Container.Owner; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool IsAnyTrue()
        {
            return PurviewPoints.IsAnyTrue() || Operations.IsAnyTrue() || BentityPurviews.IsAnyTrue();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public bool IsAllTrue(IRunningContext runningContext)
        {
            if (IsAnyTrue())
            {
                if (Operations.IsAllTrue() && BentityPurviews.IsAllTrue()
                    && runningContext.Service<IOperationService>().GetOperationsByModule(ModuleId).Count == Operations.Count)
                {
                    if (PurviewPoints.IsHighestTrue(runningContext))
                    {
                        return true;
                    }

                    return false;
                }
                else
                {
                    return false;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="layout"></param>
        /// <param name="bits"></param>
        internal void InternalSetItemBits(RightLayout layout, BitArray bits)
        {
            int position;
            if (layout.TryGetItemPosition(ModuleId, out position))
            {
                bits.Set(position, true);
            }

            foreach (PurviewPointRight purviewPointRight in PurviewPoints)
            {
                if (layout.TryGetItemPosition(purviewPointRight.Id, out position))
                {
                    bits.Set(position, true);
                }
            }

            foreach (OperationRight operationRight in Operations)
            {
                if (layout.TryGetItemPosition(operationRight.Id, out position))
                {
                    bits.Set(position, true);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="layout"></param>
        /// <param name="array"></param>
        internal void InternalSetBfieldPurviewTypesArray(RightLayout layout, BfieldPurviewTypes[] array)
        {
            int position;

            foreach (BentityPurviewValue bentityPurviewValue in BentityPurviews)
            {
                foreach(BfieldPurviewValue bfieldPurviewValue in bentityPurviewValue.Fields)
                {
                    if (layout.TryGetBfieldPosition(bentityPurviewValue.EntityName, bfieldPurviewValue.Name, out position))
                    {
                        BfieldPurviewTypes bfieldPurviewTypes = array[position];
                        bfieldPurviewTypes |= bfieldPurviewValue.Types;
                        array[position] = bfieldPurviewTypes;
                    }
                }
            }
        }
    }
}

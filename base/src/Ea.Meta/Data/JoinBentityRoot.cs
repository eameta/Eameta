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

using Ea.Data.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c1c97603-e53a-4042-a3c9-e49aa9977e67")] //0376c9c13ae54240a3c9e49aa9977e67
    public sealed class JoinBentityRoot : JoinBentity
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override string Join
        {
            get { return null; }
            set { }
        }

        /// <summary>
        /// 用于批量查询（即禁用子级）
        /// </summary>
        [XmlIgnore]
        public bool ForQuery
        {
            get => DisableChildren;
        }

        /// <summary>
        /// 禁用子级
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool DisableChildren
        {
            get;
            set;
        }

        /// <summary>
        /// 获取所有字段
        /// </summary>
        /// <returns></returns>
        public List<JoinBfield<Bfield>> GetBfields()
        {
            List<JoinBfield<Bfield>> list = new List<JoinBfield<Bfield>>();
            AddFields(new JoinSequence(Bentity.Entity), list);
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void AddOrRemoveChildren(IRunningContext runningContext)
        {
            if (DisableChildren)
            {
                return;
            }

            base.AddOrRemoveChildren(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public bool IsDependsOn(Bfield bfield)
        {
            return IsDependsOnImpl(bfield);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="joinFieldBits"></param>
        public void AssignTo(IRunningContext runningContext, JoinFieldBits joinFieldBits)
        {
            AssignTo(runningContext, string.Empty, this, joinFieldBits);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parentJoinPrefix"></param>
        /// <param name="joinBentity"></param>
        /// <param name="joinFieldBits"></param>
        private static void AssignTo(IRunningContext runningContext, string parentJoinPrefix, JoinBentity joinBentity, JoinFieldBits joinFieldBits)
        {
            BentityBfields bentityBfields = joinBentity.Fields;
            string joinPrefix = string.Concat(parentJoinPrefix, joinBentity.Join);
            JoinEntityFieldBits joinEntityFieldBits = joinFieldBits.EnsureJoinEntity(runningContext.Service<IEntityService>().Configurator, joinPrefix);

            foreach (Bfield bfield in joinBentity.Bentity.Fields)
            {
                if (bentityBfields.IsInclude(bfield.Name))
                {
                    joinEntityFieldBits.AddRange(bfield.EntityFields);
                }
            }

            foreach (JoinBentity child in joinBentity.Joins)
            {
                AssignTo(runningContext, joinPrefix, child, joinFieldBits);
            }
        }
    }
}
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

using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Data.Expressive;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 子实体
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("8dd77403-daf7-41d8-92fa-d9faf8a95083")] //0374d78df7dad84192fad9faf8a95083
    public sealed class EntityChild : EntityItem
    {
        private Entity childEntity;
        private EntitySicite childSicite;
        private JoinSegment negativeJoinSegment;
        private JoinSequence negativeJoinSequence;

        /// <summary>
        /// 
        /// </summary>
        public string ChildEntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string ChildSiciteName
        {
            get;
            set;
        }

        /// <summary>
        /// 是否加载数据（针对大子表的情况：不加载全部、不用子表编辑、用查询方式获取数据、避免在内存中处理子表）
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool DataLoad
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        public Entity ChildEntity
        {
            get { return childEntity; }
        }

        /// <summary>
        /// 
        /// </summary>
        public EntitySicite ChildSicite
        {
            get { return childSicite; }
        }

        /// <summary>
        /// 关系片段（从主表到子表的负向关系）
        /// </summary>
        public JoinSegment NegativeJoinSegment
        {
            get { return negativeJoinSegment; }
        }

        /// <summary>
        /// 关系序列（从主表到子表的负向关系）
        /// </summary>
        public JoinSequence NegativeJoinSequence
        {
            get { return negativeJoinSequence; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override ICollection<EntityField> Fields => System.Array.Empty<EntityField>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        protected override bool IsIncludeFieldImpl(string fieldName)
        {
            return false;
        }

        /// <summary>
        /// 是否与目标兼容
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        protected override bool InnerIsCompatible(EntityItem target)
        {
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityConfigurator"></param>
        internal override void Initialize(IRunningContext runningContext, EntityConfigurator entityConfigurator)
        {
            base.Initialize(runningContext, entityConfigurator);

            childEntity = entityConfigurator.Get(ChildEntityName);
            childSicite = childEntity.Sicites[ChildSiciteName];
            negativeJoinSegment = JoinSegment.Negative(childSicite);
            negativeJoinSequence = negativeJoinSegment.ToSequence();
        }
    }
}
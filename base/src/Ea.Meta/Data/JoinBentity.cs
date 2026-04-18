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
using Ea.Data.Operational;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("fcd17303-87cd-4046-8491-9bd2fbdd004e")] //0373d1fccd87464084919bd2fbdd004e
    public class JoinBentity: IJoinBentityParent
    {
        private JoinBentityCollection joins;
        private BentityBfields fields;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public IJoinBentityParent Parent
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual string Join
        {
            get;
            set;
        }

        /// <summary>
        /// 是否是简单子表
        /// </summary>
        public virtual bool IsSimple
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinSequence JoinSequence
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinBentityCollection Joins
        {
            get { return joins ??= new JoinBentityCollection() { Owner = this }; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Bentity Bentity
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityBfields Fields
        {
            get { return fields ??= new BentityBfields(); }
            set { fields = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parentJoinSequence"></param>
        /// <param name="list"></param>
        protected void AddFields(JoinSequence parentJoinSequence, List<JoinBfield<Bfield>> list)
        {
            JoinSequence currentJoinSequence = JoinSequence.Create(parentJoinSequence, JoinSequence);

            foreach (Bfield bfield in Bentity.Fields)
            {
                if (Fields.IsInclude(bfield.Name))
                {
                    list.Add(new JoinBfield<Bfield>(currentJoinSequence, bfield));
                }
            }

            foreach(JoinBentity child in Joins)
            {
                child.AddFields(currentJoinSequence, list);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Initialize(IRunningContext runningContext)
        {
            if (string.IsNullOrEmpty(Join))
            {
                JoinSequence = new JoinSequence(Parent.Bentity.Entity);
            }
            else
            {
                JoinSequence = JoinSequence.Parse(runningContext, Parent.Bentity.EntityName, Join);
            }

            Bentity = runningContext.Service<IBentityService>().Get(JoinSequence.EndEntity.Name);
            AddOrRemoveChildren(runningContext);

            foreach (JoinBentity joinBentity in Joins)
            {
                joinBentity.Initialize(runningContext);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void AddOrRemoveChildren(IRunningContext runningContext)
        {
            foreach(AbstractChildBfield childBfield in Bentity.GetFields<AbstractChildBfield>())
            {
                string join = childBfield.EntityChild.NegativeJoinSegment.ToString();

                if (Fields.IsInclude(childBfield.Name))
                {
                    if (!Joins.Contains(join))
                    {
                        JoinBentity childJoinBentity = new JoinBentity() { Join = join, IsSimple = (childBfield is AbstractSimpleChildBfield) };
                        Joins.Add(childJoinBentity);
                    }
                }
                else
                {
                    if (Joins.Contains(join))
                    {
                        Joins.Remove(join);
                    }
                }
            }
        }

        #region 处理批量查询

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="criteria"></param>
        /// <param name="parentJoinPrefix"></param>
        protected void ProcessQueryImpl(IRunningContext runningContext, ICriteria criteria, string parentJoinPrefix)
        {
            string join = string.Concat(parentJoinPrefix, Join);
        }

        #endregion

        #region 简单创建方法

        /// <summary>
        /// 创建全字段的权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <returns></returns>
        internal static JoinBentity CreateAll(IRunningContext runningContext, Bentity bentity)
        {
            JoinBentity joinBentity = new JoinBentity();
            joinBentity.Parent = new ParentWrapper(bentity);
            joinBentity.Fields.IsIncludeAll = true;
            joinBentity.Initialize(runningContext);
            return joinBentity;
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class ParentWrapper : IJoinBentityParent
        {
            readonly Bentity bentity;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="bentity"></param>
            public ParentWrapper(Bentity bentity)
            {
                this.bentity = bentity;
            }

            /// <summary>
            /// 
            /// </summary>
            Bentity IJoinBentityParent.Bentity => bentity;
        }

        #endregion
    }
}

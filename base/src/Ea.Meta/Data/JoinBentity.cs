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
using System.Linq;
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
        /// 是否禁止自动扩展子级关联（运行期从根层逐层继承，不持久化）。
        /// <para>
        /// 查询操作（<c>Queryables</c>）为 true：不自动补任何子表；
        /// 打印操作的字段范围（<c>Readables</c>）为 false：逐层扩展（子表、子表的子表都会补上）。
        /// </para>
        /// </summary>
        [XmlIgnore]
        public bool InheritDisableChildren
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
        /// <param name="bfield"></param>
        /// <returns></returns>
        protected bool IsDependsOnImpl(Bfield bfield)
        {
            if (Bentity.EntityName == bfield.Parent.EntityName)
            {
                if (Fields.IsDependsOn(bfield.Name))
                {
                    return true;
                }
            }

            foreach (JoinBentity child in Joins)
            {
                if (child.IsDependsOnImpl(bfield))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Initialize(IRunningContext runningContext)
        {
            // 根层把"不自动扩展子表"的开关（Queryables 用）带下来，逐层继承：
            // 否则深层 join 看不到根层的设置，会把关联表的子表也扩展进来。
            if (this is JoinBentityRoot root)
            {
                InheritDisableChildren = root.DisableChildren;
            }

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
                joinBentity.InheritDisableChildren = InheritDisableChildren;
                joinBentity.Initialize(runningContext);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void AddOrRemoveChildren(IRunningContext runningContext)
        {
            // 关闭"自动扩展子表"的开关逐层继承自根（Queryables 会置 true，见 JoinBentityRoot.DisableChildren）。
            if (InheritDisableChildren)
            {
                return;
            }

            // 只沿“子表链”递归扩展：根表自身，或负向（子表/明细）关联。
            // 正向关联（如 +Cus）不再扩展它的子表 —— 那是关联表的子表，不属于本单据的明细范围。
            string currentJoin = Join;
            if (this is not JoinBentityRoot
                && (string.IsNullOrEmpty(currentJoin) || currentJoin[0] != '-'))
            {
                return;
            }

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

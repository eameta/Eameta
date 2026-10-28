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
using Ea.Meta;
using Ea.Xml;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 可查询的表操作基类：在表操作之上提供「查询字段」（取数时取回哪些列）与「禁用主键字段」。
    /// <para>
    /// 平台里自己取数的操作（查询操作 <see cref="QueryOperation"/>、打印操作
    /// <see cref="Ea.Data.Printing.PrintOperation"/>）共用这套查询能力；
    /// 两者互不继承，因此 <c>is QueryOperation</c> 之类的类型判断不会被打印操作误命中。
    /// </para>
    /// <para>
    /// 「查询字段」（<see cref="Queryables"/>）决定取数时取回哪些列，
    /// 「可读字段」（<see cref="BentityOperation.Readables"/>）决定对外可见的字段范围
    /// （打印输出的字段即按它裁剪），二者口径不同。
    /// </para>
    /// </summary>
    public abstract class AbstractQueryableBentityOperation : BentityOperation
    {
        private JoinBentityRoot queryableBfields;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractQueryableBentityOperation()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentity"></param>
        protected AbstractQueryableBentityOperation(Bentity bentity)
            : base(bentity)
        {
        }

        /// <summary>
        /// 禁用主键字段
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool DisableIdField
        {
            get;
            set;
        } = false;

        /// <summary>
        /// 查询字段（取数时取回哪些列）
        /// </summary>
        public JoinBentityRoot Queryables
        {
            get { return queryableBfields ??= new JoinBentityRoot() { Parent = this, DisableChildren = true }; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                    value.DisableChildren = true;
                }
                queryableBfields = value;
            }
        }

        /// <summary>
        /// 查询字段的实体字段
        /// </summary>
        [XmlIgnore]
        public JoinFieldBits QueryableFields
        {
            get;
            private set;
        }

        /// <summary>
        /// 把查询字段应用到取数条件上（决定最终取回哪些列）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="criteria"></param>
        public void ProcessQuery(IRunningContext runningContext, ICriteria criteria)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(criteria), criteria);
            QueryableFields.ProcessQuery(runningContext, criteria);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            EnsureQueryablesDisableIdField(Queryables);
            Queryables.Initialize(runningContext);
            QueryableFields = new JoinFieldBits(Bentity.Entity);
            Queryables.AssignTo(runningContext, QueryableFields);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnReadablesInitializing(IRunningContext runningContext)
        {
            base.OnReadablesInitializing(runningContext);
            EnsureQueryablesDisableIdField(Readables);
        }

        /// <summary>
        /// 确保查询字段包含或不包含主键字段
        /// </summary>
        /// <param name="joinBentityRoot"></param>
        private void EnsureQueryablesDisableIdField(JoinBentityRoot joinBentityRoot)
        {
            if (Bentity.Entity.HasIdField)
            {
                if (DisableIdField && joinBentityRoot.Fields.IsInclude(Bentity.IdBfield.Name))
                {
                    // 确保禁用主键字段
                    if (joinBentityRoot.Fields.IsIncludeAll)
                    {
                        // 排除字段里面有主键字段
                        List<string> excludes = joinBentityRoot.Fields.Excludes != null ? joinBentityRoot.Fields.Excludes.ToList<string>() : new List<string>();
                        excludes.Add(Bentity.IdBfield.Name);
                        joinBentityRoot.Fields.Excludes = excludes.Distinct().ToArray();
                    }
                    else
                    {
                        // 包含字段里面去掉主键字段
                        List<string> includes = joinBentityRoot.Fields.Includes != null ? joinBentityRoot.Fields.Includes.ToList<string>() : new List<string>();
                        includes.Remove(Bentity.IdBfield.Name);
                        joinBentityRoot.Fields.Includes = includes.ToArray();
                    }
                }
                else if (!DisableIdField && !joinBentityRoot.Fields.IsInclude(Bentity.IdBfield.Name))
                {
                    // 确保包含主键字段
                    if (joinBentityRoot.Fields.IsIncludeAll)
                    {
                        // 排除字段里面去掉主键字段
                        List<string> excludes = joinBentityRoot.Fields.Excludes != null ? joinBentityRoot.Fields.Excludes.ToList<string>() : new List<string>();
                        excludes.Remove(Bentity.IdBfield.Name);
                        joinBentityRoot.Fields.Excludes = excludes.ToArray();
                    }
                    else
                    {
                        // 包含字段里面包含主键字段
                        List<string> includes = joinBentityRoot.Fields.Includes != null ? joinBentityRoot.Fields.Includes.ToList<string>() : new List<string>();
                        includes.Add(Bentity.IdBfield.Name);
                        joinBentityRoot.Fields.Includes = includes.Distinct().ToArray();
                    }
                }
            }
        }

        #region 模型方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParsePrimaryDependantLevel(IRunningContext runningContext, IMetaModel targetModel)
        {
            (MetaModelDependentLevel level, IMetaModel model) = base.ParsePrimaryDependantLevel(runningContext, targetModel);
            if (level == MetaModelDependentLevel.Strong)
            {
                return (level, model);
            }

            if (targetModel is Bfield targetBfield)
            {
                if (Queryables.IsDependsOn(targetBfield))
                {
                    return Max((level, model), (MetaModelDependentLevel.Breakable, this));
                }
            }

            return (level, model);
        }

        #endregion
    }
}

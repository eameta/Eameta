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
using System.Linq;
using System.Runtime.InteropServices;
using Ea.Data.Expressive;
using Ea.Globalization;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Data.Operational
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("99d77403-64d7-4eac-bd79-3ea552ddd63c")] //0374d799d764ac4ebd793ea552ddd63c
    public sealed class QueryOperation : BentityOperation
    {
        private JoinBentityRoot queryableBfields;

        /// <summary>
        /// 
        /// </summary>
        public QueryOperation()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentity"></param>
        public QueryOperation(Bentity bentity)
            : base(bentity)
        {
        }

        #region 批量查询字段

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
        /// 批量查询字段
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
        /// 批量查询字段实体字段
        /// </summary>
        public JoinFieldBits QueryableFields
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="criteria"></param>
        public void ProcessQuery(IRunningContext runningContext, ICriteria criteria)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(criteria), criteria);
            QueryableFields.ProcessQuery(runningContext, criteria);
        }

        #endregion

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

            DisplayName.AddCandidate(new ObjectMultilingualText(UsualText.Query));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnReadablesInitializing(IRunningContext runningContext)
        {
            EnsureQueryablesDisableIdField(Readables);
        }

        /// <summary>
        /// 确保批量查询字段包含或不包含主键字段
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
    }
}
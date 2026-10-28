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
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;
using Ea.Properties;

namespace Ea.Data.Citing
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class CiteRequirement<T> : CiteRequirement
        where T : AbstractCiteBfield
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        /// <param name="require"></param>
        protected CiteRequirement(T bfield, string require): base(bfield, require)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public T Bfield
        {
            get { return (T)CiteBfield; }
        }
    }

    /// <summary>
    /// 引用依赖关系
    /// </summary>
    public abstract class CiteRequirement
    {
        private readonly AbstractCiteBfield citeBfield;
        private readonly string require;
        private CiteRequirementCollection container;
        private int hits;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="citeBfield"></param>
        /// <param name="require"></param>
        protected CiteRequirement(AbstractCiteBfield citeBfield, string require)
        {
            this.citeBfield = citeBfield;
            this.require = require;
        }

        /// <summary>
        /// 引用字段
        /// </summary>
        public AbstractCiteBfield CiteBfield
        {
            get { return citeBfield; }
        }

        /// <summary>
        /// 引用字段所属表
        /// </summary>
        public string Owner
        {
            get { return citeBfield.Parent.EntityName; }
        }

        /// <summary>
        /// 依赖表，即引用目标表
        /// </summary>
        public string Require
        {
            get { return require; }
        }

        /// <summary>
        /// 
        /// </summary>
        public CiteRequirementCollection Container
        {
            get { return container; }
            internal set { container = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Hits
        {
            get { return hits; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal void Hit()
        {
            hits++;
            container.Hits();
        }

        /// <summary>
        /// 创建筛选条件
        /// </summary>
        /// <param name="requireData"></param>
        /// <returns></returns>
        internal abstract Expression CreateCondition(Edata requireData);

        /// <summary>
        /// 断开关系
        /// </summary>
        /// <param name="requireData"></param>
        /// <param name="dependantData"></param>
        /// <returns></returns>
        internal abstract bool Break(Edata requireData, Edata dependantData);
    }
}

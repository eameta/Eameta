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

using Ea.Data.Command;
using Ea.Expressive;
using Ea.Properties;
using System.Collections.Generic;

namespace Ea.Data.Citing
{
    /// <summary>
    /// 按所属表归集引用字段（按引用删除模式区分）
    /// </summary>
    public sealed class BentityRequirement
    {
        private readonly Bentity bentity;
        private readonly CiteRequirementCollection @break = new CiteRequirementCollection();
        private readonly CiteRequirementCollection cascading = new CiteRequirementCollection();
        private readonly CiteRequirementCollection none = new CiteRequirementCollection(true, 10);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentity"></param>
        public BentityRequirement(Bentity bentity)
        {
            this.bentity = bentity;
        }

        /// <summary>
        /// 引用字段所属表
        /// </summary>
        public Bentity Bentity
        {
            get { return bentity; }
        }

        /// <summary>
        /// 引用字段所属表
        /// </summary>
        public string EntityName
        {
            get { return bentity.EntityName; }
        }

        /// <summary>
        /// 
        /// </summary>
        public CiteRequirementCollection Break
        {
            get { return @break; }
        }

        /// <summary>
        /// 
        /// </summary>
        public CiteRequirementCollection Cascading
        {
            get { return cascading; }
        }

        /// <summary>
        /// 
        /// </summary>
        public CiteRequirementCollection None
        {
            get { return none; }
        }

        #region 检查引用，有引用时抛出异常

        /// <summary>
        /// 检查引用，有引用时抛出异常
        /// </summary>
        /// <param name="dao"></param>
        /// <param name="requireData">被引用数据</param>
        internal void CheckAll(IDao dao, Edata requireData)
        {
            if (None.Count == 0)
            {
                return;
            }

            // 无标识（无主键）表的引用已按级联删除处理，不参与删除检查
            if (!Bentity.Entity.HasIdField)
            {
                return;
            }

            ICriteria criteria = dao.CreateCriteria(EntityName);
            ProcessCriteria(criteria, requireData, None);
            criteria.SetMaxResults(1);

            Edata dependantData = criteria.UniqueResult();
            if (dependantData == null)
            {
                return;
            }

            // 数据被引用，不能删除
            // 不能删除数据“{0}”（{1}），因为已被数据“{2}”({3})引用。
            IRunningContext runningContext = dao.RunningContext;
            Kernel kernel = runningContext.Kernel;
            IBentityService bentityService = runningContext.Service<IBentityService>();
            string token1 = requireData.GetToken(kernel);
            string bentity1DisplayName = bentityService.Get(requireData.EntityName).DisplayName.Get(runningContext) ?? requireData.EntityName;
            string token2 = dependantData.GetToken(kernel);
            string bentity2DisplayName = Bentity.DisplayName.Get(runningContext) ?? EntityName;
            throw new ValidatingException(Formatter.String(Resources.Ex_Ea_Data_Citing_CiteRequirement_CannotDeleting,
                                                                token1,
                                                                bentity1DisplayName,
                                                                token2,
                                                                bentity2DisplayName));
        }

        #endregion

        #region 断开引用

        /// <summary>
        /// 断开引用
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="requireData"></param>
        internal void BreakAll(IRunningContext runningContext, Edata requireData)
        {
            if (Break.Count == 0)
            {
                return;
            }

            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(EntityName);
            ProcessCriteria(criteria, requireData, Break);

            // 无标识表无法断开关系，只能直接删除
            if (!Bentity.Entity.HasIdField)
            {
                runningContext.Actuator<IDao>().Delete(criteria);
                return;
            }

            foreach (Edata dependantData in criteria.List())
            {
                BreakOne(runningContext, requireData, dependantData);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="requireData"></param>
        /// <param name="dependantData"></param>
        private void BreakOne(IRunningContext runningContext, Edata requireData, Edata dependantData)
        {
            int counter = 0;
            foreach(CiteRequirement citeRequirement in Break)
            {
                if(citeRequirement.Break(requireData, dependantData))
                {
                    counter++;
                }
            }

            if (counter > 0)
            {
                EdataModifyCommand.Execute(runningContext, dependantData);
            }
        }

        #endregion

        #region 删除

        /// <summary>
        /// 删除依赖指定数据的所有数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="requireData"></param>
        internal void DeleteAll(IRunningContext runningContext, Edata requireData)
        {
            if (Cascading.Count == 0)
            {
                return;
            }

            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(EntityName);
            ProcessCriteria(criteria, requireData, Cascading);

            // 无标识表采用直接删除方式
            if (!Bentity.Entity.HasIdField)
            {
                runningContext.Actuator<IDao>().Delete(criteria);
                return;
            }

            foreach (Edata dependantData in criteria.List())
            {
                EdataDeleteCommand.Execute(runningContext, dependantData.DataKey);
            }
        }

        #endregion

        /// <summary>
        /// 为查询接口增加筛选条件
        /// </summary>
        /// <param name="criteria"></param>
        /// <param name="requireData"></param>
        /// <param name="citeRequirements"></param>
        private void ProcessCriteria(ICriteria criteria, Edata requireData, CiteRequirementCollection citeRequirements)
        {
            Expression or = null;
            foreach (CiteRequirement citeRequirement in citeRequirements)
            {
                or = Expression.Or(or, citeRequirement.CreateCondition(requireData));
            }
            criteria.Add(or);

            // 排除所有将要删除的数据（无标识表没有标识列，无法按标识排除）
            if (Bentity.Entity.HasIdField)
            {
                ICollection<Comb> deletingIds = criteria.Dao.GetAllDeletings(EntityName);
                if (deletingIds.Count > 0)
                {
                    criteria.Add(new NotExpression(new InExpression(Bentity.Entity.IdField.ToExpression(), deletingIds)));
                }
            }
        }
    }
}
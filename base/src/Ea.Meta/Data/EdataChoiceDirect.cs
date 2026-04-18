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

using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class EdataChoiceDirect : IEdataChoice
    {
        readonly List<Comb> ids;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="ids"></param>
        public EdataChoiceDirect(string entityName, IEnumerable<Comb> ids)
        {
            EntityName = entityName;
            this.ids = new(ids);
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IList<Comb> GetResult(IRunningContext runningContext)
        {
            return ids.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ICriteria GetCriteria(IRunningContext runningContext)
        {
            Entity entity = runningContext.Service<IEntityService>().Get(EntityName);
            Expression expression = new InExpression(entity.IdField.ToExpression(), ValueExpression.CreateAll(ids.ToArray()));
            return runningContext.Actuator<IDao>().CreateCriteria(EntityName).Add(expression);
        }
    }
}

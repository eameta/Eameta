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

using Ea.Globalization;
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
    internal sealed class BentityConfiguratorHandler : IBentityConfiguratorHandler
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentities"></param>
        /// <returns></returns>
        public IEnumerable<Bentity> OnBeforeAdding(IRunningContext runningContext, ICollection<Bentity> bentities)
        {
            List<Bentity> results = new List<Bentity>();

            foreach (Bentity bentity in bentities)
            {
                Entity entity = runningContext.Service<IEntityService>().Get(bentity.EntityName);
                if (bentity.Type == BentityType.Tree && entity.Tree.Spread)
                {
                    results.Add(CreateTreeSpread(runningContext, bentity, entity));
                }
            }

            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentity"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        private static Bentity CreateTreeSpread(IRunningContext runningContext, Bentity bentity, Entity entity)
        {
            Bentity spread = new Bentity(true);
            spread.EntityName = entity.Tree.GetSpreadEntityName();
            spread.Id = bentity.Id.Xor(Comb.NewComb(entity.Name, spread.EntityName));
            spread.Type = BentityType.Automatic;
            spread.ModuleId = bentity.ModuleId;
            spread.DisplayName.AddCandidate(new FormatMultilingualText(new PlainMultilingualText("{0}{1}"), bentity.DisplayName, new ObjectMultilingualText(UsualText.Spread)));

            SiciteBfield current = new SiciteBfield(EntityTree.SPREAD_SICITE_CURRENT, EntityTree.SPREAD_SICITE_CURRENT);
            current.DisplayName.AddCandidate(new ObjectMultilingualText(UsualBfield.Current));
            current.Id = spread.Id.Xor(Comb.NewComb(spread.EntityName, EntityTree.SPREAD_SICITE_CURRENT));
            spread.Fields.Add(current);

            SiciteBfield descendant = new SiciteBfield(EntityTree.SPREAD_SICITE_DESCENDANT, EntityTree.SPREAD_SICITE_DESCENDANT);
            descendant.DisplayName.AddCandidate(new ObjectMultilingualText(UsualBfield.Descendant));
            descendant.Id = spread.Id.Xor(Comb.NewComb(spread.EntityName, EntityTree.SPREAD_SICITE_DESCENDANT));
            spread.Fields.Add(descendant);

            return spread;
        }
    }
}

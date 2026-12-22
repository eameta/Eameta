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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Redundant
{
    /// <summary>
    /// 冗余模型支持服务
    /// </summary>
    [Service(typeof(RedundantService), typeof(IEntityService), typeof(IBentityService))]
    sealed class RedundantService: AbstractService
    {
        private Dictionary<string, RedundantSubscribing> subscribings;

        /// <summary>
        /// 
        /// </summary>
        public ICollection<RedundantSubscribing> Subscribings
        {
            get => subscribings.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            base.OnStart(runningContext);

            subscribings = new Dictionary<string, RedundantSubscribing>();
            foreach(Bentity bentity in runningContext.Service<IBentityService>().Configurator.Bentities)
            {
                foreach(AbstractNativeBfield bfield in bentity.GetFields<AbstractNativeBfield>())
                {
                    if (bfield.IsRedundant)
                    {
                        // 按冗余关联字段分组：同一关联字段上的多个冗余字段共用一个订阅，
                        // 这样来源数据变化时一次回写全部冗余字段，触发器标识也不会重复。
                        string citeBfieldFullName = bfield.RedundantCiteBfield.GetFullName();
                        RedundantSubscribing subscribing;
                        if (subscribings.TryGetValue(citeBfieldFullName, out subscribing))
                        {
                            subscribing.Add(bfield);
                        }
                        else
                        {
                            subscribings.Add(citeBfieldFullName, new RedundantSubscribing(bfield));
                        }
                    }
                }
            }

            foreach(RedundantSubscribing subscribing in subscribings.Values)
            {
                subscribing.Initialize();
            }
        }
    }
}

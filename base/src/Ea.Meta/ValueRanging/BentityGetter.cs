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

using Ea.Data;
using Ea.Data.Grouping;
using Ea.Data.Printing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.ValueRanging
{
    /// <summary>
    /// 
    /// </summary>
    public static class BentityGetter
    {
        /// <summary>
        /// 全部表及视图
        /// </summary>
        public sealed class All: IBentityValueRangeBentityGetter
        {
            /// <summary>
            /// 
            /// </summary>
            bool IBentityValueRangeBentityGetter.IntIdOptional => true;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <returns></returns>
            /// <param name="arg"></param>
            public ICollection<Bentity> Get(IRunningContext runningContext, string arg)
            {
                List<Bentity> bentities = new List<Bentity>();
                foreach (Bentity bentity in runningContext.Service<IBentityService>().Configurator.Bentities)
                {
                    bentities.Add(bentity);
                }
                return bentities;
            }
        }

        /// <summary>
        /// 整数键字典
        /// </summary>
        public sealed class IntId: IBentityValueRangeBentityGetter
        {
            /// <summary>
            /// 
            /// </summary>
            bool IBentityValueRangeBentityGetter.IntIdOptional => false;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <returns></returns>
            /// <param name="arg"></param>
            public ICollection<Bentity> Get(IRunningContext runningContext, string arg)
            {
                List<Bentity> bentities = new List<Bentity>();
                foreach (Bentity bentity in runningContext.Service<IBentityService>().Configurator.Bentities)
                {
                    if (bentity.Entity.Type == EntityType.Table && bentity.Entity.HasIntIdField)
                    {
                        bentities.Add(bentity);
                    }
                }
                return bentities;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public sealed class Id : IBentityValueRangeBentityGetter
        {
            /// <summary>
            /// 
            /// </summary>
            bool IBentityValueRangeBentityGetter.IntIdOptional => true;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <returns></returns>
            /// <param name="arg"></param>
            public ICollection<Bentity> Get(IRunningContext runningContext, string arg)
            {
                List<Bentity> bentities = new List<Bentity>();
                foreach (Bentity bentity in runningContext.Service<IBentityService>().Configurator.Bentities)
                {
                    if (bentity.Entity.Type != EntityType.Table && bentity.Entity.HasIdField)
                    {
                        continue;
                    }
                    bentities.Add(bentity);
                }
                return bentities;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public sealed class IdWithoutConst : IBentityValueRangeBentityGetter
        {
            /// <summary>
            /// 
            /// </summary>
            bool IBentityValueRangeBentityGetter.IntIdOptional => true;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <returns></returns>
            /// <param name="arg"></param>
            public ICollection<Bentity> Get(IRunningContext runningContext, string arg)
            {
                List<Bentity> bentities = new List<Bentity>();
                foreach (Bentity bentity in runningContext.Service<IBentityService>().Configurator.Bentities)
                {
                    if (bentity.Entity.Type == EntityType.Table && bentity.Entity.HasIdField && !bentity.IsConstant)
                    {
                        bentities.Add(bentity);
                    }
                }
                return bentities;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public sealed class IdWithoutIntId : IBentityValueRangeBentityGetter
        {
            /// <summary>
            /// 
            /// </summary>
            bool IBentityValueRangeBentityGetter.IntIdOptional => false;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <returns></returns>
            /// <param name="arg"></param>
            public ICollection<Bentity> Get(IRunningContext runningContext, string arg)
            {
                List<Bentity> bentities = new List<Bentity>();
                foreach (Bentity bentity in runningContext.Service<IBentityService>().Configurator.Bentities)
                {
                    if (bentity.Entity.Type == EntityType.Table && bentity.Entity.HasIdField && !bentity.Entity.HasIntIdField)
                    {
                        bentities.Add(bentity);
                    }
                }
                return bentities;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public sealed class IdToken : IBentityValueRangeBentityGetter
        {
            /// <summary>
            /// 
            /// </summary>
            bool IBentityValueRangeBentityGetter.IntIdOptional => true;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <returns></returns>
            /// <param name="arg"></param>
            public ICollection<Bentity> Get(IRunningContext runningContext, string arg)
            {
                List<Bentity> bentities = new List<Bentity>();
                foreach (Bentity bentity in runningContext.Service<IBentityService>().Configurator.Bentities)
                {
                    if (bentity.Entity.Type == EntityType.Table && bentity.Entity.HasIdField && bentity.Entity.HasTokenField)
                    {
                        bentities.Add(bentity);
                    }
                }
                return bentities;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public sealed class IdTokenWithoutIntId : IBentityValueRangeBentityGetter
        {
            /// <summary>
            /// 
            /// </summary>
            bool IBentityValueRangeBentityGetter.IntIdOptional => false;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <returns></returns>
            /// <param name="arg"></param>
            public ICollection<Bentity> Get(IRunningContext runningContext, string arg)
            {
                List<Bentity> bentities = new List<Bentity>();
                foreach (Bentity bentity in runningContext.Service<IBentityService>().Configurator.Bentities)
                {
                    if (bentity.Entity.Type == EntityType.Table && bentity.Entity.HasIdField && bentity.Entity.HasTokenField && !bentity.Entity.HasIntIdField)
                    {
                        bentities.Add(bentity);
                    }
                }
                return bentities;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public sealed class HasGroupBy : IBentityValueRangeBentityGetter
        {
            /// <summary>
            /// 
            /// </summary>
            bool IBentityValueRangeBentityGetter.IntIdOptional => true;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <returns></returns>
            /// <param name="arg"></param>
            public ICollection<Bentity> Get(IRunningContext runningContext, string arg)
            {
                List<Bentity> bentities = new List<Bentity>();
                foreach (Bentity bentity in runningContext.Service<IBentityService>().Configurator.Bentities)
                {
                    if(runningContext.Service<IGroupByService>().GetAll(bentity.EntityName).Count > 0)
                    {
                        bentities.Add(bentity);
                    }
                }
                return bentities;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public sealed class HasPrintTemplate : IBentityValueRangeBentityGetter
        {
            /// <summary>
            /// 
            /// </summary>
            bool IBentityValueRangeBentityGetter.IntIdOptional => true;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <returns></returns>
            /// <param name="arg"></param>
            public ICollection<Bentity> Get(IRunningContext runningContext, string arg)
            {
                List<Bentity> bentities = new List<Bentity>();
                foreach (Bentity bentity in runningContext.Service<IBentityService>().Configurator.Bentities)
                {
                    if (runningContext.Service<IPrintTemplateService>().GetAll(bentity.EntityName).Count > 0)
                    {
                        bentities.Add(bentity);
                    }
                }
                return bentities;
            }
        }
    }
}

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
using System.Collections;
using System.Collections.Generic;
using Ea.Data.Citing;
using Ea.Properties;
using Ea.Security;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class BentityConfigurator
    {
        private readonly Dictionary<string, Bentity> dictionary;
        private readonly Dictionary<int, Bentity> snBentities;
        private readonly string hash;
        private readonly CiteDependantManager citeDependants;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentities"></param>
        internal BentityConfigurator(IRunningContext runningContext, ICollection<Bentity> bentities)
        {
            List<Bentity> allBentities = new List<Bentity>(bentities);
            dictionary = new Dictionary<string, Bentity>(bentities.Count);
            snBentities = new Dictionary<int, Bentity>(bentities.Count);
            Hasher hasher = new Hasher(HashType.Sha1);

            // 执行处理器加载前方法
            foreach (IBentityConfiguratorHandler handler in GetHandlers(runningContext.Kernel))
            {
                IEnumerable<Bentity> appendixs = handler.OnBeforeAdding(runningContext, bentities);
                allBentities.AddRange(appendixs);
            }

            // 排序确保Hash计算的一致性
            allBentities.Sort((bentity1, bentity2) => string.CompareOrdinal(bentity1.EntityName, bentity2.EntityName));
            // 先加入
            foreach (Bentity bentity in allBentities)
            {
                hasher.Write(bentity.MetaHash ?? string.Empty);
                dictionary.Add(bentity.EntityName, bentity);
            }
            hash = hasher.End().GetHash(BinaryFormatType.ZBase32);

            // 然后初始化
            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            foreach (Bentity bentity in dictionary.Values)
            {
                bentity.Initialize(runningContext, entityConfigurator.Get, this);
                snBentities.Add(bentity.Entity.Sn, bentity);
            }
            // 两次初始化
            foreach (Bentity bentity in dictionary.Values)
            {
                bentity.Initialize(runningContext, entityConfigurator.Get, this);
            }

            citeDependants = new CiteDependantManager(this);
        }

        /// <summary>
        /// 
        /// </summary>
        public string Hash
        {
            get { return hash; }
        }

        /// <summary>
        /// 
        /// </summary>
        public CiteDependantManager CiteDependants
        {
            get { return citeDependants; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public Bentity Get(string entityName)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            try
            {
                return dictionary[entityName];
            }
            catch(KeyNotFoundException ex)
            {
                throw new BentityException(Formatter.String(Resources.Ex_Ea_Data_BentityConfigurator_NotFoundByName, entityName), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sn"></param>
        /// <returns></returns>
        public Bentity Get(int sn)
        {
            try
            {
                return snBentities[sn];
            }
            catch (KeyNotFoundException ex)
            {
                throw new BentityException(Formatter.String(Resources.Ex_Ea_Data_BentityConfigurator_NotFoundBySn, sn), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bentity"></param>
        /// <returns></returns>
        public bool TryGet(string entityName, out Bentity bentity)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            return dictionary.TryGetValue(entityName, out bentity);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entitySn"></param>
        /// <param name="bentity"></param>
        /// <returns></returns>
        public bool TryGet(int entitySn, out Bentity bentity)
        {
            return snBentities.TryGetValue(entitySn, out bentity);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        public ICollection<Bentity> Bentities
        {
            get { return dictionary.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public List<Bentity> GetAll(BentityType type)
        {
            return CUtil.Filter(dictionary.Values, delegate(Bentity bentity) { return bentity.Type == type; });
        }

        #region 处理器

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        internal static IEnumerable<IBentityConfiguratorHandler> GetHandlers(Kernel kernel)
        {
            return kernel.ObjectPool.GetSingleton<Handlers>(() => new Handlers(kernel));
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class Handlers : IEnumerable<IBentityConfiguratorHandler>
        {
            readonly ICollection<IBentityConfiguratorHandler> handlers;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            public Handlers(Kernel kernel)
            {
                handlers = kernel.Extension.CreateInstances<IBentityConfiguratorHandler>();
            }

            public IEnumerator<IBentityConfiguratorHandler> GetEnumerator()
            {
                return handlers.GetEnumerator();
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return handlers.GetEnumerator();
            }
        }

        #endregion
    }
}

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
using System.Reflection;
using Ea.Meta;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IBentityService), typeof(IEntityService), typeof(IModuleService))]
    sealed class BentityService : AbstractPrimaryMetaModelService, IBentityService
    {
        private readonly IList<Bentity> emptyBentities = new List<Bentity>().AsReadOnly();

        private BentityConfigurator configurator;
        private IDictionary<Comb, List<Bentity>> moduleBentities;
        private IDictionary<Comb, Bfield> idBfields;
        private Bentity[] anyones;
        private Bentity[] numericAnyones;
        private List<Bentity>[] type2Bentities;

        /// <summary>
        /// 
        /// </summary>
        public BentityConfigurator Configurator
        {
            get { return configurator; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public Bentity Get(string entityName)
        {
            ArgumentValidation.CheckNull(nameof(entityName), entityName);
            return Configurator.Get(entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sn"></param>
        /// <returns></returns>
        public Bentity Get(int sn)
        {
            return Configurator.Get(sn);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bentity"></param>
        /// <returns></returns>
        public bool TryGet(string entityName, out Bentity bentity)
        {
            return Configurator.TryGet(entityName, out bentity);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entitySn"></param>
        /// <param name="bentity"></param>
        /// <returns></returns>
        public bool TryGet(int entitySn, out Bentity bentity)
        {
            return Configurator.TryGet(entitySn, out bentity);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="fullName"></param>
        /// <returns></returns>
        public T GetBfield<T>(string fullName) where T: Bfield
        {
            ArgumentValidation.CheckEmpty(nameof(fullName), fullName);
            string[] args = fullName.Split(Formatter.DOT_CHAR);
            if (args.Length != 2)
            {
                throw new ArgumentException(string.Format("Cannot found Bfield with fullName \"{0}\".", fullName), nameof(fullName));
            }
            return Get(args[0]).Fields.Get<T>(args[1]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="bfieldId"></param>
        /// <returns></returns>
        public T GetBfield<T>(Comb bfieldId) where T : Bfield
        {
            ArgumentValidation.CheckEmpty(nameof(bfieldId), bfieldId);
            try
            {
                return (T)idBfields[bfieldId];
            }
            catch(KeyNotFoundException ex)
            {
                throw new BentityException(string.Format("Cannot found bfield by id {0}.", bfieldId), ex);
            }
            catch(InvalidCastException ex)
            {
                throw new BentityException(string.Format("Bfield is not cast to {0}.", typeof(T).Name), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="bfieldId"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public bool TryGetBfield<T>(Comb bfieldId, out T bfield) where T : Bfield
        {
            ArgumentValidation.CheckEmpty(nameof(bfieldId), bfieldId);

            if (!idBfields.TryGetValue(bfieldId, out Bfield bf))
            {
                bfield = default;
                return false;
            }

            try
            {
                bfield = (T)bf;
                return true;
            }
            catch (InvalidCastException ex)
            {
                throw new BentityException(string.Format("Bfield is not cast to {0}.", typeof(T).Name), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return configurator.Bentities;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public ICollection<Bentity> GetAllByModule(Comb moduleId)
        {
            List<Bentity> bentities;
            if (moduleBentities.TryGetValue(moduleId, out bentities))
            {
                return bentities.AsReadOnly();
            }
            return emptyBentities;
        }

        /// <summary>
        /// 获取任一表
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public Bentity GetAnyone(BentityType type)
        {
            return anyones[(int)type];
        }

        /// <summary>
        /// 获取任一表（有数值字段）
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public Bentity GetNumericAnyone(BentityType type)
        {
            return numericAnyones[(int)type];
        }

        /// <summary>
        /// 获取指定类的全部表单
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public ICollection<Bentity> GetAll(BentityType type)
        {
            return type2Bentities[(int)type].AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            base.OnStart(runningContext);
            configurator = new BentityConfigurator(runningContext, MetaUtil.GetAllEvery<Bentity>(runningContext, Bentity.META_PATH_ROOT, MetaSearchDepth.Children, true));
            moduleBentities = new Dictionary<Comb, List<Bentity>>();
            idBfields = new Dictionary<Comb, Bfield>();
            anyones = new Bentity[(int)BentityType.View + 1];
            numericAnyones = new Bentity[anyones.Length];
            type2Bentities = new List<Bentity>[anyones.Length];

            foreach(BentityType bentityType in Enum.GetValues(typeof(BentityType)))
            {
                type2Bentities[(int)bentityType] = new List<Bentity>();
            }

            foreach (Bentity bentity in configurator.Bentities)
            {
                CUtil.EnsureList<Comb, Bentity>(moduleBentities, bentity.Module.Id).Add(bentity);
                // 是否为有数值字段的表
                bool hasNumeric = false;
                foreach(Bfield bfield in bentity.Fields)
                {
                    if (bfield.Id.IsEmpty)
                    {
                        throw new BentityException(string.Format("Id of the bfield \"{0}.{1}\" is invalid empty.", bentity.EntityName, bfield.Name));
                    }

                    try
                    {
                        idBfields.Add(bfield.Id, bfield);
                        if (bfield is AbstractNumericBfield && !hasNumeric)
                        {
                            hasNumeric = true;
                        }
                    }
                    catch (ArgumentException)
                    {
                        throw new BentityException(string.Format("Id \"{0}\" of the bfield \"{1}.{2}\" has existed.", bfield.Id, bentity.EntityName, bfield.Name));
                    }
                }

                if (anyones[(int)bentity.Type] == null)
                {
                    anyones[(int)bentity.Type] = bentity;
                }
                if (hasNumeric && numericAnyones[(int)bentity.Type] == null)
                {
                    numericAnyones[(int)bentity.Type] = bentity;
                }
                type2Bentities[(int)bentity.Type].Add(bentity);
            }
        }
    }
}

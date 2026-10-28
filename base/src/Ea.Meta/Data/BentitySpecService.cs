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
    [Service(typeof(IBentitySpecService), typeof(IBentityService))]
    sealed class BentitySpecService : AbstractPrimaryMetaModelService, IBentitySpecService
    {
        private Dictionary<Comb, BentitySpec> idDictionary;
        private Dictionary<Type, BentitySpec> typeDictionary;
        private Dictionary<string, BentitySpec> nameDictionary;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public T GetValid<T>() where T: BentitySpec
        {
            return (T)EnsureValid(typeDictionary[typeof(T)]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="bentitySpec"></param>
        /// <returns></returns>
        public bool TryGetValid<T>(out T bentitySpec) where T : BentitySpec
        {
            BentitySpec value;
            if (TryGetValidImpl(typeof(T), out value))
            {
                bentitySpec = (T)value;
                return true;
            }

            bentitySpec = default(T);
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public BentitySpec GetValid(Type type)
        {
            return EnsureValid(typeDictionary[type]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public BentitySpec GetValid(Comb id)
        {
            return EnsureValid(idDictionary[id]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="spec"></param>
        /// <returns></returns>
        private BentitySpec EnsureValid(BentitySpec spec)
        {
            if (!spec.IsValid())
            {
                throw new BentityException(String.Format("Bentity spec \"{0}\" is not valid, Please build or rebuild \"{0}\" bentity spec.", spec.GetType()));
            }
            return spec;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<BentitySpec> GetAll()
        {
            return idDictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="spec"></param>
        /// <returns></returns>
        public bool TryGetValid(Type type, out BentitySpec spec)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return TryGetValidImpl(type, out spec);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="spec"></param>
        /// <returns></returns>
        private bool TryGetValidImpl(Type type, out BentitySpec spec)
        {
            spec = typeDictionary[type];
            if (spec.IsValid())
            {
                return true;
            }

            spec = null;
            return false;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public bool IsValid(Type type)
        {
            return typeDictionary[type].IsValid();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="spec"></param>
        /// <returns></returns>
        public bool TryGet(Type type, out BentitySpec spec)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            return typeDictionary.TryGetValue(type, out spec);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Type GetType(Comb id)
        {
            return idDictionary[id].GetType();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public bool Contains(string entityName)
        {
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            return nameDictionary.ContainsKey(entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return idDictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string OnStartWithResult(IRunningContext runningContext)
        {
            string result = null;
            Kernel kernel = runningContext.Kernel;

            idDictionary = new Dictionary<Comb, BentitySpec>();
            typeDictionary = new Dictionary<Type, BentitySpec>();
            nameDictionary = new Dictionary<string, BentitySpec>();

            Dictionary<Comb, Type> specRegistry = new Dictionary<Comb, Type>();
            foreach (Type specType in kernel.Extension.SimpleClass(typeof(BentitySpec)).Types)
            {
                specRegistry.Add(kernel.GetTypeId(specType), specType);
            }

            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, BentitySpec.META_PATH_ROOT, MetaSearchDepth.Children, true, false))
            {
                Comb typeId = Plain.DeserializeComb(MetaUtil.LastSegment(metaItem.Path));
                if (!specRegistry.ContainsKey(typeId))
                {
                    Logger.WarnFormat("MetaItem {0} is useless, because cannot find BentitySpec.", metaItem.Path);
                    continue;
                }

                try
                {
                    IPrimaryMetaModel model = metaItem.Deserialize<IPrimaryMetaModel>(kernel);
                    model.Initialize(runningContext);
                    AddBentitySpec((BentitySpec)model);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(String.Format("MetaItem {0} fail to create BentitySpec.", metaItem.Path), ex);
                        continue;
                    }
                    throw;
                }
            }

            // 补上没有使用的表规格（提供入口，方便需要的时候配置）
            foreach(Type specType in specRegistry.Values)
            {
                if (!typeDictionary.ContainsKey(specType))
                {
                    BentitySpec bentitySpec = kernel.CreateInstance<BentitySpec>(specType);
                    try
                    {
                        ((IPrimaryMetaModel)bentitySpec).Initialize(runningContext);
                    }
                    catch
                    {
                        // 忽略空创建的表规格
                    }
                    AddBentitySpec(bentitySpec);
                }
            }

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bentitySpec"></param>
        private void AddBentitySpec(BentitySpec bentitySpec)
        {
            idDictionary.Add(bentitySpec.Id, bentitySpec);
            typeDictionary.Add(bentitySpec.GetType(), bentitySpec);
            if (bentitySpec.IsValid())
            {
                nameDictionary.Add(bentitySpec.EntityName, bentitySpec);
            }
        }
    }
}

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
using Ea.Meta;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IPresenceKeyService))]
    sealed class PresenceKeyService : AbstractPrimaryMetaModelService, IPresenceKeyService
    {
        private IList<PresenceKey> keys;
        private Dictionary<Type, List<PresenceKey>> typeKeys;

        /// <summary>
        /// 
        /// </summary>
        public ICollection<PresenceKey> Keys
        {
            get { return keys; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public IList<PresenceKey> GetAll(Type type)
        {
            ArgumentValidation.CheckNull(nameof(type), type);
            List<PresenceKey> list;
            return typeKeys.TryGetValue(type, out list) ? list.AsReadOnly() : new List<PresenceKey>().AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public IList<T> GetAll<T>() where T: PresenceKey
        {
            List<PresenceKey> list;
            return typeKeys.TryGetValue(typeof(T), out list) ? list.ConvertAll<T>(item => (T)item) : new List<T>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            List<Presence> presences = new List<Presence>();
            foreach (PresenceKey key in runningContext.Service<IPresenceKeyService>().Keys)
            {
                Presence presence;
                if (key.TryGet(runningContext, out presence))
                {
                    presences.Add(presence);
                }
            }
            return presences;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="path"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        bool IPrimaryMetaModelService.TryGet(IRunningContext runningContext, string path, out IPrimaryMetaModel model)
        {
            // 去掉根部分
            string localPath = path.Substring(PresenceKey.META_PATH_ROOT.Length + 1);
            PresenceKey presenceKey = runningContext.Plain.Deserialize<PresenceKey>(localPath);

            Presence presence;
            if (runningContext.TryGetTemporary(presenceKey.BuildMetaPath(), out IPrimaryMetaModel initializingModel))
            {
                // 这里返回初始化中的模型，避免死循环
                model = initializingModel;
                return true;
            }

            if (presenceKey.TryGet(runningContext, out presence))
            {
                model = presence;
                // 初始化之前暂存
                runningContext.SetTemporary(presence);
                model.Initialize(runningContext);
                return true;
            }

            model = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnStart(IRunningContext runningContext)
        {
            Kernel kenel = runningContext.Kernel;

            keys = new List<PresenceKey>();
            typeKeys = new Dictionary<Type, List<PresenceKey>>();
            int localPathStart = PresenceKey.META_PATH_ROOT.Length + 1;
            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, PresenceKey.META_PATH_ROOT, MetaSearchDepth.Descendant, true, true))
            {
                PresenceKey key = kenel.Plain.Deserialize<PresenceKey>(metaItem.Path.Substring(localPathStart));
                keys.Add(key);

                Type keyType = key.GetType();
                List<PresenceKey> typeList;
                if (!typeKeys.TryGetValue(keyType, out typeList))
                {
                    typeKeys.Add(keyType, typeList = new List<PresenceKey>());
                }
                typeList.Add(key);
            }
            keys = ((List<PresenceKey>) keys).AsReadOnly();
        }
    }
}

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
using System.Net.NetworkInformation;
using System.Reflection;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractSingletonMetaModelService<T> : AbstractService, ISingletonMetaModelService<T>
        where T : class, ISingletonMetaModel, new()
    {
        private T model;
        private IList models;

        /// <summary>
        /// 
        /// </summary>
        public T Model
        {
            get { return model; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ISingletonMetaModel SingletonMetaModel
        {
            get { return model; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public IEnumerable GetModels(IRunningContext runningContext)
        {
            return models;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="path"></param>
        /// <param name="_model"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, string path, out IPrimaryMetaModel _model)
        {
            if (path == model.MetaPath)
            {
                _model = model;
                return true;
            }

            _model = null;
            return false;
        }

        /// <summary>
        /// 是否跳过元数据读取
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual bool IsSkipReadingMeta(IRunningContext runningContext)
        {
            return false;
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
            string metaPath = MetaUtil.GetModelManager(kernel).GetProvider(typeof(T)).RootPath;

            MetaItem metaItem = null;
            if (!IsSkipReadingMeta(runningContext))
            {
                if (MetaUtil.TryGetEvery(runningContext, metaPath, false, out metaItem))
                {
                    try
                    {
                        model = metaItem.Deserialize<T>(kernel);
                    }
                    catch (Exception ex)
                    {
                        if (kernel.SkipMetaError)
                        {
                            result = ex.Message;
                            Logger.Error(String.Format("MetaItem {0} fail to create {1}.", metaItem.Path, typeof(T).FullName), ex);
                        }
                        else
                        {
                            throw;
                        }
                    }
                }
            }

            if (model == null)
            {
                model = new T();
            }

            try
            {
                model.Initialize(runningContext);
            }
            catch(Exception ex)
            {
                if (kernel.SkipMetaError)
                {
                    result = ex.Message;
                    Logger.Error(String.Format("Fail to initialize meta model {0}: {1}.", typeof(T).FullName, metaItem?.Path), ex);
                }
                else
                {
                    throw;
                }
            }

            models = new List<T>(new T[] { model }).AsReadOnly();
            return result;
        }
    }
}

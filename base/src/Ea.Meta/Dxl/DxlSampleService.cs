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
using Ea.Meta;
using Ea.Operational;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Dxl
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IDxlSampleService), typeof(IOperationService), typeof(IBentityService))]
    sealed class DxlSampleService : AbstractPrimaryMetaModelService, IDxlSampleService
    {
        private Dictionary<Comb, DxlSample> idDictionary;
        private Dictionary<Comb, List<DxlSample>> moduleSamples;

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="id"></param>
        /// <returns></returns>
        public T Get<T>(Comb id) where T: DxlSample
        {
            return (T)idDictionary[id];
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
        public IEnumerable<DxlSample> All
        {
            get { return idDictionary.Values; }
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
            idDictionary = new Dictionary<Comb, DxlSample>();
            moduleSamples = new Dictionary<Comb, List<DxlSample>>();

            foreach (DxlSample sample in MetaUtil.GetAllEvery<DxlSample>(runningContext, DxlSample.META_PATH, MetaSearchDepth.Descendant, true))
            {
                try
                {
                    ((IPrimaryMetaModel)sample).Initialize(runningContext);
                    idDictionary.Add(sample.Id, sample);
                    CUtil.EnsureList<Comb, DxlSample>(moduleSamples, sample.Operation.Module.Id).Add(sample);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(sample, "Fail to initialize.", ex);
                        continue;
                    }
                    throw;
                }
            }

            return result;
        }
    }
}

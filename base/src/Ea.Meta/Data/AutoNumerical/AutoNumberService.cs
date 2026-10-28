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

using Ea.Meta;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Data.AutoNumerical
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IAutoNumberService), typeof(IBentityService))]
    sealed class AutoNumberService : AbstractPrimaryMetaModelService, IAutoNumberService
    {
        private IList<AutoNumber> all;
        private Dictionary<string, Dictionary<string, AutoNumber>> dictionary;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bfieldName"></param>
        /// <returns></returns>
        public AutoNumber Get(string entityName, string bfieldName)
        {
            ArgumentValidation.CheckEmpty(nameof(entityName), entityName);
            ArgumentValidation.CheckEmpty(nameof(bfieldName), bfieldName);

            try
            {
                return dictionary[entityName][bfieldName];
            }
            catch(Exception ex)
            {
                throw new EaException($"Cannot find AutoNumber by {entityName}.{bfieldName}.", ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return all;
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
            all = new List<AutoNumber>();
            dictionary = new Dictionary<string, Dictionary<string, AutoNumber>>();

            foreach (AutoNumber autoNumber in MetaUtil.GetAllEvery<AutoNumber>(runningContext, AutoNumber.META_PATH_ROOT, MetaSearchDepth.Descendant, true))
            {
                Add(autoNumber);
                try
                {
                    ((IPrimaryMetaModel)autoNumber).Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        Remove(autoNumber);
                        result = ex.Message;
                        Logger.Error(ex);
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            foreach(Bentity bentity in runningContext.Service<IBentityService>().GetModels(runningContext))
            {
                foreach(AutoNumberBfield autoNumberBfield in bentity.GetFields<AutoNumberBfield>())
                {
                    if (!CUtil.EnsureGet(dictionary, bentity.EntityName).ContainsKey(autoNumberBfield.Name))
                    {
                        AutoNumber autoNumber = new AutoNumber(autoNumberBfield);
                        Add(autoNumber);
                        try
                        {
                            ((IPrimaryMetaModel)autoNumber).Initialize(runningContext);
                        }
                        catch (Exception ex)
                        {
                            if (kernel.SkipMetaError)
                            {
                                Remove(autoNumber);
                                result = ex.Message;
                                Logger.Error(ex);
                            }
                            else
                            {
                                throw;
                            }
                        }
                    }
                }
            }

            ((List<AutoNumber>)all).Sort((autoNumber1, autoNumber2) =>
            {
                return Bfield.Compare(runningContext, autoNumber1.Bfield, autoNumber2.Bfield);
            });
            all = ((List<AutoNumber>)all).AsReadOnly();

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="autoNumber"></param>
        private void Add(AutoNumber autoNumber)
        {
            Dictionary<string, AutoNumber> entityDict = CUtil.EnsureGet<string, Dictionary<string, AutoNumber>>(dictionary, autoNumber.EntityName);
            entityDict.Add(autoNumber.BfieldName, autoNumber);
            all.Add(autoNumber);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="autoNumber"></param>
        private void Remove(AutoNumber autoNumber)
        {
            all.Remove(autoNumber);
            if (dictionary.TryGetValue(autoNumber.EntityName, out var entityDict))
            {
                entityDict.Remove(autoNumber.BfieldName);
            }
        }
    }
}

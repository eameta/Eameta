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
using Ea.Operational;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Ea.Data.Printing
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(IPrintTemplateService), typeof(IBentityService), typeof(IOperationService))]
    public sealed class PrintTemplateService : AbstractPrimaryMetaModelService, IPrintTemplateService
    {
        private static readonly IList<PrintTemplate> EmptyTemplates = new List<PrintTemplate>().AsReadOnly();

        private Dictionary<Comb, PrintTemplate> dictionary;
        private Dictionary<string, List<PrintTemplate>> entityMap;
        private Dictionary<Comb, List<PrintTemplate>> operationMap;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public PrintTemplate Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="template"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out PrintTemplate template)
        {
            return dictionary.TryGetValue(id, out template);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<PrintTemplate> GetAll()
        {
            return dictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public ICollection<PrintTemplate> GetAll(string entityName)
        {
            if (string.IsNullOrEmpty(entityName))
            {
                return EmptyTemplates;
            }

            List<PrintTemplate> templates;
            if (entityMap.TryGetValue(entityName, out templates))
            {
                return templates.AsReadOnly();
            }
            return EmptyTemplates;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operationId"></param>
        /// <returns></returns>
        public ICollection<PrintTemplate> GetAll(Comb operationId)
        {
            if (operationId.IsEmpty)
            {
                return EmptyTemplates;
            }

            List<PrintTemplate> templates;
            if (operationMap.TryGetValue(operationId, out templates))
            {
                return templates.AsReadOnly();
            }
            return EmptyTemplates;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operation"></param>
        /// <returns></returns>
        public PrintTemplate GetDefault(PrintOperation operation)
        {
            ArgumentValidation.CheckNull(nameof(operation), operation);

            List<PrintTemplate> templates;
            if (!operationMap.TryGetValue(operation.Id, out templates) || templates.Count == 0)
            {
                return null;
            }

            if (!operation.DefaultTemplateId.IsEmpty)
            {
                foreach (PrintTemplate template in templates)
                {
                    if (template.Id == operation.DefaultTemplateId)
                    {
                        return template;
                    }
                }

                // 默认模板已被删除：退回第一个模板，保证打印入口仍然可用
                Logger.WarnFormat("Default print template \"{0}\" of print operation \"{1}\" is not exists.", operation.DefaultTemplateId, operation.Id);
            }

            return templates[0];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return dictionary.Values;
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

            dictionary = new Dictionary<Comb, PrintTemplate>();
            entityMap = new Dictionary<string, List<PrintTemplate>>();
            operationMap = new Dictionary<Comb, List<PrintTemplate>>();

            foreach (PrintTemplate template in MetaUtil.GetAllEvery<PrintTemplate>(runningContext, PrintTemplate.META_PATH_ROOT, MetaSearchDepth.Descendant, true))
            {
                try
                {
                    ((IPrimaryMetaModel)template).Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    if (kernel.SkipMetaError)
                    {
                        result = ex.Message;
                        Logger.Error(template, "Fail to initialize.", ex);
                        continue;
                    }
                    throw;
                }

                dictionary.Add(template.Id, template);
                CUtil.EnsureList<Comb, PrintTemplate>(operationMap, template.OperationId).Add(template);

                string entityName = template.Bentity?.EntityName;
                if (!string.IsNullOrEmpty(entityName))
                {
                    CUtil.EnsureList<string, PrintTemplate>(entityMap, entityName).Add(template);
                }
            }

            // 模板按标识排序，保证「未设置默认模板时取第一个模板」的结果稳定
            foreach (List<PrintTemplate> templates in operationMap.Values)
            {
                templates.Sort((template1, template2) => Comparer<Comb>.Default.Compare(template1.Id, template2.Id));
            }

            return result;
        }
    }
}

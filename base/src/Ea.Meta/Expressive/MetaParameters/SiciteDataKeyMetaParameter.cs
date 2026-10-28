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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Xml;

namespace Ea.Expressive.MetaParameters
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("976f7703-0ea1-4a94-a8ad-1487715db85b")] //03776f97a10e944aa8ad1487715db85b
    public sealed class SiciteDataKeyMetaParameter: AbstractMetaParameter<DataKey>, ISiciteDataKeyVariableParameter
    {
        private IList<string> entityNames;
        private Int32Expression entitySnExpression;

        /// <summary>
        /// 实体表
        /// </summary>
        public string EntityName { get; set; }

        /// <summary>
        /// 筛选条件
        /// </summary>
        public Expression FilterCondition { get; set; }

        /// <summary>
        /// 获取数据类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override DataType GetDataType(IRunningContext runningContext)
        {
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        public string IdParameterName { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        /// <returns></returns>
        public IEnumerable<string> GetAllEntityNames(IRunningContext runningContext, EntityConfigurator configurator)
        {
            return entityNames;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public bool IsMatch(IRunningContext runningContext, EntityConfigurator configurator, string entityName)
        {
            return EntityName == entityName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public Expression GetEntitySnExpression(IRunningContext runningContext)
        {
            return entitySnExpression;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            IdParameterName = Name + "_Id";
            entityNames = new List<string>() { EntityName }.AsReadOnly();
            entitySnExpression = new Int32Expression(runningContext.Service<IEntityService>().Get(EntityName).Sn);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override string GetDefaultValueDisplayText(IRunningContext runningContext)
        {
            object value = GetDefaultValue(runningContext);
            if (value == null)
            {
                return null;
            }

            return GetValueDisplayText(runningContext, (DataKey)value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public override string GetValueDisplayText(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            object value = GetValue(runningContext, expressionContext);
            if (value == null)
            {
                return null;
            }

            return GetValueDisplayText(runningContext, (DataKey)value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private string GetValueDisplayText(IRunningContext runningContext, DataKey value)
        {
            if (value.IsEmpty)
            {
                return string.Empty;
            }

            return Inquiry.GetToken(runningContext, value);
        }
    }
}

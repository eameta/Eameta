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

using Ea.Authorization;
using Ea.Data;
using Ea.Expressive;
using Ea.Individual;
using Ea.Xml;
using Quartz.Util;
using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Ea.Web.UI
{
    /// <summary>
    /// 参数值个性化（及用户型参数值）
    /// </summary>
    [GuidAttribute("9b2d9303-84c4-4921-b2a0-8693a3e2a5ab")] //03932d9bc4842149b2a08693a3e2a5ab
    public sealed class MetaParameterValueIndividuality : Individuality, ISerializationIndividuality
    {
        /// <summary>
        /// 
        /// </summary>
        public MetaParameterValueIndividuality()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaParameter"></param>
        public MetaParameterValueIndividuality(AbstractMetaParameter metaParameter)
        {
            Target = metaParameter.Id.ToString();
            UserKey = Principal.Current.Identity.UserKey;
            Type = metaParameter.Type;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Value
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Type Type
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public object TypedValue
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="metaParameter"></param>
        /// <param name="value"></param>
        public void SetValue(Kernel kernel, AbstractMetaParameter metaParameter, object value)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckNull(nameof(metaParameter), metaParameter);
            ArgumentValidation.CheckNull(nameof(value), value);

            if (metaParameter.Id.ToString() != Target)
            {
                throw new ArgumentException("参数错误");
            }

            if (value.GetType() != metaParameter.Type)
            {
                throw new ArgumentException("参数类型不匹配");
            }

            TypedValue = value;
            Value = kernel.Plain.Serialize(TypedValue);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeImpl(IRunningContext runningContext)
        {
            Comb parameterId = Comb.Parse(Target);
            AbstractMetaParameter parameter= runningContext.Service<IMetaParameterService>().Get(parameterId);
            Type = parameter.Type;
            TypedValue = runningContext.Kernel.Plain.Deserialize(Type, Value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="bentitySpec"></param>
        /// <param name="data"></param>
        void ISerializationIndividuality.Deserialize(Kernel kernel, IndividualityBentitySpec bentitySpec, Edata data)
        {
            Value = data.GetString(bentitySpec.ContentBfield.EntityFieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        string ISerializationIndividuality.Serialize(Kernel kernel)
        {
            return kernel.Plain.Serialize(TypedValue);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="table"></param>
        /// <param name="tableIndividuality"></param>
        /// <returns></returns>
        public static bool TryGet(IRunningContext runningContext, AbstractMetaParameter parameter, out MetaParameterValueIndividuality individuality)
        {
            return TryGet(runningContext, parameter.Id.ToString(), out individuality);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parameter"></param>
        public static void Delete(IRunningContext runningContext, AbstractMetaParameter parameter)
        {
            Delete(runningContext, Util.GetTypeFixedId(typeof(MetaParameterValueIndividuality)), Principal.Current.Identity.UserKey, parameter.Id.ToString());
        }
    }
}

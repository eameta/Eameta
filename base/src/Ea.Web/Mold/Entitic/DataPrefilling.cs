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

using Ea.Data.Filling;
using Ea.Expressive;
using Ea.PlainSerialization;
using Ea.Xml;
using System.Collections.Generic;

namespace Ea.Web.Mold.Entitic
{
    /// <summary>
    /// 数据预装填，用于在正式编辑前执行装填数据动作
    /// </summary>
    public sealed class DataPrefilling
    {
        PlainDictionary predefinedSources;
        PlainDictionary sources;

        /// <summary>
        /// 预定义装填
        /// </summary>
        public Comb PredefinedFillingId
        {
            get;
            set;
        }

        /// <summary>
        /// 预定义装填数据源
        /// </summary>
        public PlainDictionary PredefinedSources
        {
            get => predefinedSources ??= new();
            set => predefinedSources = value;
        }

        /// <summary>
        /// 普通装填的元模型标识
        /// </summary>
        public MetaModelKey FillingKey
        {
            get;
            set;
        }

        /// <summary>
        /// 普通装填数据源
        /// </summary>
        public PlainDictionary Sources
        {
            get => sources ??= new();
            set => sources = value;
        }

        /// <summary>
        /// 执行装填
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        public void Fill(IRunningContext runningContext, Edata data)
        {
            if (!PredefinedFillingId.IsEmpty)
            {
                FillPredefined(runningContext, data, FillingSettings.Default);
            }

            if (FillingKey != null)
            {
                FillNormal(runningContext, null, data, FillingSettings.Default);
            }
        }

        /// <summary>
        /// 执行装填
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentityFilling"></param>
        /// <param name="data"></param>
        /// <param name="settings"></param>
        public void Fill(IRunningContext runningContext, BentityFilling bentityFilling, Edata data, FillingSettings settings)
        {
            if (!PredefinedFillingId.IsEmpty)
            {
                FillPredefined(runningContext, data, settings);
            }

            if (bentityFilling != null)
            {
                FillNormal(runningContext, bentityFilling, data, settings);
            }
        }

        #region 执行预定义装填

        /// <summary>
        /// 执行预定义装填
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="settings"></param>
        private void FillPredefined(IRunningContext runningContext, Edata data, FillingSettings settings)
        {
            PredefinedFilling predefinedFilling = runningContext.Service<IPredefinedFillingService>().Get(PredefinedFillingId);

            ExpressionContext expressionContext = new ExpressionContext(null, predefinedFilling.ExpressionResource);
            // 装填初始数据
            AddSourcesTo(runningContext, expressionContext, PredefinedSources);
            expressionContext.VariableSources.Set(predefinedFilling.TargetSourcePrefix, data);

            predefinedFilling.Fill(runningContext, expressionContext, settings);
        }

        #endregion

        #region 执行普通装填

        /// <summary>
        /// 执行普通装填
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bentityFilling"></param>
        /// <param name="data"></param>
        /// <param name="settings"></param>
        private void FillNormal(IRunningContext runningContext, BentityFilling bentityFilling, Edata data, FillingSettings settings)
        {
            if (bentityFilling == null)
            {
                bentityFilling = (BentityFilling)MetaModelManager.GetInstance(runningContext.Kernel).Get(runningContext, FillingKey);
            }

            ExpressionContext expressionContext = new ExpressionContext(null, bentityFilling.ExpressionResource);
            // 装填初始数据
            AddSourcesTo(runningContext, expressionContext, Sources);
            expressionContext.VariableSources.Set(bentityFilling.TargetSourcePrefix, data);

            bentityFilling.Fill(runningContext, expressionContext, settings);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="sources"></param>
        private static void AddSourcesTo(IRunningContext runningContext, ExpressionContext expressionContext, PlainDictionary sources)
        {
            ExpressionResource expressionResource = expressionContext.Resource;
            foreach (KeyValuePair<string, object> keyValue in sources)
            {
                if (expressionResource.Variables.TryGet(keyValue.Key, out DataItemResource dir))
                {
                    Entity entity = dir.GetSpec<Entity>();
                    Comb dataId = (Comb)keyValue.Value;
                    Edata data;
                    if (dataId.IsEmpty)
                    {
                        data = new Edata(entity);
                    }
                    else
                    {
                        data = Inquiry.Get(runningContext, entity.Name, dataId);
                    }
                    expressionContext.VariableSources.Set(dir.GlobalName, data);
                }
                else
                {
                    IParameter parameter = expressionResource.Parameters.Get(runningContext, keyValue.Key);
                    expressionContext.Parameters.Set(parameter.Name, keyValue.Value);
                }
            }
        }

        #region 简单序列化

        /// <summary>
        /// 
        /// </summary>
        internal sealed class PlainSerializer : AbstractPlainSerializer<DataPrefilling>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override DataPrefilling Deserialize(Kernel kernel, string text)
            {
                text = Util.UnzipBase64Url(text);
                string[] array = Plain.DeserializeStringArray(text);
                DataPrefilling dataPrefilling = new();
                if (!string.IsNullOrEmpty(array[0]))
                {
                    dataPrefilling.PredefinedFillingId = Plain.DeserializeComb(array[0]);
                }
                if (!string.IsNullOrEmpty(array[1]))
                {
                    dataPrefilling.FillingKey = kernel.Plain.Deserialize<MetaModelKey>(array[1]);
                }
                if (!string.IsNullOrEmpty(array[2]))
                {
                    dataPrefilling.PredefinedSources = XmlUtil.Deserialize<PlainDictionary>(kernel, array[2]);
                }
                if (!string.IsNullOrEmpty(array[3]))
                {
                    dataPrefilling.Sources = XmlUtil.Deserialize<PlainDictionary>(kernel, array[3]);
                }
                return dataPrefilling;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, DataPrefilling value)
            {
                string[] array = new string[4];
                if (!value.PredefinedFillingId.IsEmpty)
                {
                    array[0] = value.PredefinedFillingId.ToString();
                }
                if (value.FillingKey != null)
                {
                    array[1] = value.FillingKey.ToString();
                }
                if (value.PredefinedSources.Count > 0)
                {
                    array[2] = XmlUtil.Serialize(kernel, value.PredefinedSources);
                }
                if (value.Sources.Count > 0)
                {
                    array[3] = XmlUtil.Serialize(kernel, value.Sources);
                }
                return Util.ZipBase64Url(Plain.Serialize(array));
            }
        }

        #endregion
    }
}

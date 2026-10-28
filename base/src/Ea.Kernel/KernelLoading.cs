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
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using Ea.Data;
using Ea.Extensive;
using Ea.Globalization;
using Ea.Meta;
using Ea.Xml;

namespace Ea
{
    /// <summary>
    /// 内核加载属性
    /// </summary>
    [Serializable]
    [Guid("1d986c03-1a3b-4899-8d70-8c3d9a89e70b")] // 036c981d3b1a99488d708c3d9a89e70b
    public sealed class KernelLoading
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private const string TYPE_ID = "036c981d3b1a99488d708c3d9a89e70b"; // 1d986c03-1a3b-4899-8d70-8c3d9a89e70b

        /// <summary>
        /// 保存插件配置的元数据的路径
        /// </summary>
        public const string META_PATH = "__KERNEL_LOADING__";

        /// <summary>
        /// 文件名
        /// </summary>
        internal const string FILE_NAME = "KernelLoading.txt";

        /// <summary>
        /// 
        /// </summary>
        public const string RES_IS_EMPTY = "IsEmpty";

        private AddinLoading addin;
        private CultureLoading culture;

        /// <summary>
        /// 
        /// </summary>
        public KernelLoading()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="all"></param>
        public KernelLoading(bool all)
        {
            addin = new AddinLoading(all);
        }

        /// <summary>
        /// 
        /// </summary>
        public AddinLoading Addin
        {
            get { return addin ?? (addin = new AddinLoading()); }
            set { addin = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public CultureLoading Culture
        {
            get { return culture ?? (culture = new CultureLoading()); }
            set { culture = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Serialize()
        {
            EncodingStringWriter sw = new EncodingStringWriter(Encoding.UTF8);
            XmlWriter xmlWriter = XmlUtil.CreateWriter(sw, 4);

            xmlWriter.WriteStartElement(GetType().Name);
            xmlWriter.WriteAttributeString(XmlClass.PROPERTY_TYPE_ID, TYPE_ID);

            if (Addin != null)
            {
                Addin.WriteXml(xmlWriter, "Addin");
            }

            if (Culture != null)
            {
                Culture.WriteXml(xmlWriter, "Culture");
            }

            //
            xmlWriter.WriteEndElement();

            xmlWriter.Flush();
            return sw.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ICommand CreateSetCommand(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            MetaItem metaItem = new MetaItem(runningContext.Kernel.Properties.License.CurrentStoreType, META_PATH);
            metaItem.Content = Serialize();
            return MetaUtil.CreateSetCommand(runningContext, metaItem);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xml"></param>
        /// <returns></returns>
        public static KernelLoading Deserialize(string xml)
        {
            ArgumentValidation.CheckNull("xml", xml);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xml);

            KernelLoading kernelLoading = new KernelLoading();
            if (xmlDoc.DocumentElement != null)
            {
                // Addin
                XmlNode addinNode = xmlDoc.DocumentElement.SelectSingleNode("Addin");
                if (addinNode != null)
                {
                    kernelLoading.addin = AddinLoading.Deserialize(addinNode);
                }

                // Culture
                XmlNode cultureNode = xmlDoc.DocumentElement.SelectSingleNode("Culture");
                if (cultureNode != null)
                {
                    kernelLoading.culture = CultureLoading.Deserialize(cultureNode);
                }
            }

            return kernelLoading;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static KernelLoading TryLoadFromMeta(IRunningContext runningContext)
        {
            MetaItem metaItem;
            if (MetaUtil.TryGetEvery(runningContext, META_PATH, false, out metaItem))
            {
                try
                {
                    return Deserialize(metaItem.Content);
                }
                catch(Exception ex)
                {
                    Logger.Error("Load KernelLoading from meta error.", ex);
                }
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static KernelLoading GetDefault()
        {
            return Deserialize(InternalReadDefaultXml());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal static string InternalReadDefaultXml()
        {
            using (Stream stream = typeof(AddinLoading).Assembly.GetManifestResourceStream("Ea.KernelLoading.default.xml"))
            {
                if (stream == null)
                {
                    throw new AddinLoadException("Not Found Ea.KernelLoading.default.xml.");
                }

                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
        }
    }
}
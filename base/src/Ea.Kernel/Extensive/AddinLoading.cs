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
using Ea.Meta;
using Ea.Xml;

namespace Ea.Extensive
{
    /// <summary>
    /// 插件加载
    /// </summary>
    [Serializable]
    [Guid("a5986c03-cbbe-4e11-8c97-2bd71bfbbc18")] // 036c98a5becb114e8c972bd71bfbbc18
    public sealed class AddinLoading
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private const string TYPE_ID = "036c98a5becb114e8c972bd71bfbbc18";

        /// <summary>
        /// 
        /// </summary>
        public const string RES_IS_EMPTY = "IsEmpty";

        private AddinLoadingItemCollection items;
        private readonly bool all;
        [NonSerialized]
        private readonly HashSet<string> forecasts = new HashSet<string>(); 

        /// <summary>
        /// 
        /// </summary>
        public AddinLoading()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="all"></param>
        public AddinLoading(bool all)
        {
            this.all = all;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool All
        {
            get { return all; }
        }

        /// <summary>
        /// 插件加载项集合
        /// </summary>
        public AddinLoadingItemCollection Items
        {
            get { return items ??= new AddinLoadingItemCollection(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="addin"></param>
        /// <returns></returns>
        public bool Contains(Addin addin)
        {
            ArgumentValidation.CheckNull(nameof(addin), addin);
            return all || Items.Contains(addin.Id);
        }

        #region 预报机制，存放已加载以及正在加载中的插件，用于在插件加载时提前判断插件是否位于允许加载集合中

        /// <summary>
        /// 存放正在加载中的插件
        /// </summary>
        internal HashSet<string> Forecasts
        {
            get { return forecasts; }
        }

        /// <summary>
        /// 增加预报
        /// </summary>
        /// <param name="addin"></param>
        internal void AddForecast(Addin addin)
        {
            forecasts.Add(addin.AssemblyName.Name);
            foreach(string thirdParty in addin.ThirdParties)
            {
                forecasts.Add(thirdParty);
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlWriter"></param>
        /// <param name="tagName"></param>
        /// <returns></returns>
        internal void WriteXml(XmlWriter xmlWriter, string tagName)
        {
            xmlWriter.WriteStartElement(tagName);

            xmlWriter.WriteAttributeString(XmlClass.PROPERTY_TYPE_ID, TYPE_ID);
            xmlWriter.WriteStartElement(nameof(Items));

            // 
            foreach (AddinLoadingItem item in Items)
            {
                item.WriteXml(xmlWriter);
            }

            // </Items>
            xmlWriter.WriteEndElement();

            // </AddingLoading>
            xmlWriter.WriteEndElement();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="root"></param>
        /// <returns></returns>
        internal static AddinLoading Deserialize(XmlNode root)
        {
            AddinLoading addinLoading = new AddinLoading();
            if (root != null)
            {
                XmlNodeList nodes = root.SelectNodes($"{nameof(Items)}/{nameof(AddinLoadingItem)}");
                if (nodes != null)
                {
                    foreach (XmlNode xmlNode in nodes)
                    {
                        AddinLoadingItem item = new AddinLoadingItem();
                        item.LoadXml(xmlNode);
                        addinLoading.Items.Add(item);
                    }
                }
            }

            return addinLoading;
        }
    }
}
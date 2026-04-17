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
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using Ea.Data;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Globalization
{
    /// <summary>
    /// 文化区域加载
    /// </summary>
    [Serializable]
    [GuidAttribute("ab986c03-58d6-4e0c-84ef-a346f5bcd81c")] //036c98abd6580c4e84efa346f5bcd81c
    public sealed class CultureLoading : IDisposable
    {
        private const string TYPE_ID = "036c98abd6580c4e84efa346f5bcd81c";

        /// <summary>
        /// 
        /// </summary>
        public const string RES_IS_EMPTY = "IsEmpty";

        private readonly object syncLock = new object();
        private volatile bool initialized;
        private bool disposed;

        private string[] cultures;
        private IList<CultureInfo> cultureInfos;
        private Dictionary<string, CultureInfo> cultureMap;

        private volatile string[] uiCultures;
        private IList<CultureInfo> uiCultureInfos;
        private Dictionary<string, CultureInfo> uiCultureMap;


        /// <summary>
        /// 
        /// </summary>
        public CultureLoading()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public string[] Cultures
        {
            get { return cultures; }
            set
            {
                lock (syncLock)
                {
                    cultures = value;
                    initialized = false;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public CultureInfo GetCurrent(CultureInfo culture)
        {
            EnsureInitalized();

            if (culture != null && cultureMap.TryGetValue(culture.Name, out var ci))
            {
                return ci;
            }

            return cultureInfos.Count > 0 ? cultureInfos[0] : CultureInfo.CurrentCulture;
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<CultureInfo> CultureInfos
        {
            get
            {
                EnsureInitalized();
                return cultureInfos;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public string[] UiCultures
        {
            get { return uiCultures; }
            set
            {
                lock (syncLock)
                {
                    uiCultures = value;
                    initialized = false;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public CultureInfo GetCurrentUi(CultureInfo culture)
        {
            EnsureInitalized();

            if (culture != null && uiCultureMap.TryGetValue(culture.Name, out var ci))
            {
                return ci;
            }

            return uiCultureInfos.Count > 0 ? uiCultureInfos[0] : CultureInfo.CurrentUICulture;
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<CultureInfo> UiCultureInfos
        {
            get
            {
                EnsureInitalized();
                return uiCultureInfos;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void EnsureInitalized()
        {
            if (initialized)
            {
                return;
            }

            lock (syncLock)
            {
                if (initialized)
                {
                    return;
                }

                IList<CultureInfo> cultureInfos = new List<CultureInfo>();
                Dictionary<string, CultureInfo> cultureMap = new Dictionary<string, CultureInfo>();
                if (cultures != null)
                {
                    foreach (string cultureName in cultures)
                    {
                        CultureInfo cultureInfo = CultureInfo.GetCultureInfo(cultureName);
                        cultureInfos.Add(cultureInfo);
                        cultureMap.Add(cultureInfo.Name, cultureInfo);
                    }
                }
                if (cultureInfos.Count == 0)
                {
                    cultureInfos.Add(CultureInfo.CurrentCulture);
                    cultureMap.Add(CultureInfo.CurrentCulture.Name, CultureInfo.CurrentCulture);
                }
                cultureInfos = ((List<CultureInfo>)cultureInfos).AsReadOnly();


                IList<CultureInfo> uiCultureInfos = new List<CultureInfo>();
                Dictionary<string, CultureInfo> uiCultureMap = new Dictionary<string, CultureInfo>();
                if (uiCultures != null)
                {
                    foreach (string cultureName in uiCultures)
                    {
                        CultureInfo cultureInfo = CultureInfo.GetCultureInfo(cultureName);
                        uiCultureInfos.Add(cultureInfo);
                        uiCultureMap.Add(cultureInfo.Name, cultureInfo);
                    }
                }
                if (uiCultureInfos.Count == 0)
                {
                    uiCultureInfos.Add(CultureInfo.CurrentUICulture);
                    uiCultureMap.Add(CultureInfo.CurrentUICulture.Name, CultureInfo.CurrentUICulture);
                }
                uiCultureInfos = ((List<CultureInfo>)uiCultureInfos).AsReadOnly();

                this.cultureInfos = cultureInfos;
                this.cultureMap = cultureMap;

                this.uiCultureInfos = uiCultureInfos;
                this.uiCultureMap = uiCultureMap;

                initialized = true;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlWriter"></param>
        /// <param name="tagName"></param>
        /// <returns></returns>
        internal void WriteXml(XmlWriter xmlWriter, string tagName)
        {
            xmlWriter.WriteStartElement(tagName);

            if (cultures != null)
            {
                xmlWriter.WriteAttributeString("Cultures", string.Join(Formatter.COMMA, cultures));
            }
            if (uiCultures != null)
            {
                xmlWriter.WriteAttributeString("UiCultures", string.Join(Formatter.COMMA, UiCultures));
            }

            xmlWriter.WriteAttributeString(XmlClass.PROPERTY_TYPE_ID, TYPE_ID);

            // </AddingLoading>
            xmlWriter.WriteEndElement();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="root"></param>
        /// <returns></returns>
        internal static CultureLoading Deserialize(XmlNode root)
        {
            CultureLoading cultureLoading = new CultureLoading();
            if (root != null)
            {
                string culturesString = XmlUtil.ReadAttr(root, nameof(Cultures), null);
                if (!String.IsNullOrEmpty(culturesString))
                {
                    cultureLoading.Cultures = culturesString.Split(Formatter.COMMA_CHAR);
                }

                string uiCulturesString = XmlUtil.ReadAttr(root, nameof(UiCultures), null);
                if (!String.IsNullOrEmpty(uiCulturesString))
                {
                    cultureLoading.UiCultures = uiCulturesString.Split(Formatter.COMMA_CHAR);
                }
            }

            return cultureLoading;
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            if (disposed) return;

            lock (syncLock)
            {
                if (disposed) return;

                cultureMap?.Clear();
                uiCultureMap?.Clear();
                disposed = true;
            }
        }
    }
}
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
using System.Runtime.InteropServices;
using System.Xml;
using Ea.Xml;

namespace Ea.Extensive
{
    /// <summary>
    /// 插件加载项
    /// </summary>
    [Serializable]
    [GuidAttribute("a7986c03-dad5-41f3-ad1a-7538776aaf5c")] //036c98a7d5daf341ad1a7538776aaf5c
    public sealed class AddinLoadingItem
    {
        private const string TYPE_ID = "036c98a7d5daf341ad1a7538776aaf5c"; // a7986c03-dad5-41f3-ad1a-7538776aaf5c

        /// <summary>
        /// 
        /// </summary>
        public AddinLoadingItem()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="assemblyName"></param>
        /// <param name="comment"></param>
        public AddinLoadingItem(Comb id, string assemblyName, string comment)
        {
            Id = id;
            AssemblyName = assemblyName;
            Comment = comment;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string AssemblyName
        {
            get;
            set;
        }

        /// <summary>
        /// 备注
        /// </summary>
        public string Comment
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlWriter"></param>
        public void WriteXml(XmlWriter xmlWriter)
        {
            xmlWriter.WriteStartElement(nameof(AddinLoadingItem));

            xmlWriter.WriteAttributeString(nameof(Id), Plain.Serialize(Id));
            if (!string.IsNullOrEmpty(AssemblyName))
            {
                xmlWriter.WriteAttributeString(nameof(AssemblyName), AssemblyName);
            }
            if (!string.IsNullOrEmpty(Comment))
            {
                xmlWriter.WriteAttributeString(nameof(Comment), Comment);
            }

            xmlWriter.WriteAttributeString(XmlClass.PROPERTY_TYPE_ID, TYPE_ID);
            xmlWriter.WriteEndElement();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="root"></param>
        /// <returns></returns>
        public void LoadXml(XmlNode root)
        {
            Id = Plain.DeserializeComb(XmlUtil.ReadAttr(root, nameof(Id)));
            AssemblyName = XmlUtil.ReadAttr(root, nameof(AssemblyName), null);
            Comment = XmlUtil.ReadAttr(root, nameof(Comment), null);
        }

        /// <summary>
        /// 是否已加载
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public bool IsLoaded(IRunningContext runningContext)
        {
            return runningContext.Kernel.Addin.TryGet(Id, out _);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="designAddin"></param>
        /// <returns></returns>
        public bool TryGetDesign(IRunningContext runningContext, out Addin designAddin)
        {
            ArgumentValidation.CheckNull(nameof(runningContext),runningContext);
            foreach (Addin addin in runningContext.Kernel.Addin.Addins)
            {
                if (addin.DesignFor == Id)
                {
                    designAddin = addin;
                    return true;
                }
            }

            designAddin = null;
            return false;
        }
    }
}
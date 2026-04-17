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

using Ea.Authentication;
using Ea.Data;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    public class AuthenticationProperties
    {
        /// <summary>
        /// 诊断进入IP（用于需要非本机进入诊断页面的情况，如：进行了二次路由的云服务器）
        /// </summary>
        public DiagnosisAccessCollection DiagnosisAccesses
        {
            get;
            set;
        } = new DiagnosisAccessCollection();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ipString"></param>
        /// <returns></returns>
        public bool ContainsDiagnosisAccessIpAddress(string ipString)
        {
            return !string.IsNullOrEmpty(ipString) && DiagnosisAccesses != null && DiagnosisAccesses.Contains(ipString);
        }

        /// <summary>
        /// 诊断码
        /// </summary>
        public string DiagnosisAccessCode
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="authenticationNode"></param>
        /// <returns></returns>
        public static IEnumerable<DiagnosisAccess> GetAllDiagnosisAccesses(XmlElement authenticationNode)
        {
            ArgumentValidation.CheckNull(nameof(authenticationNode), authenticationNode);
            XmlElement diagnosisAccessesNode = XmlUtil.EnsureElement(authenticationNode, nameof(DiagnosisAccesses));
            return DiagnosisAccess.Parse(diagnosisAccessesNode);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="authenticationNode"></param>
        /// <param name="ip"></param>
        /// <param name="comment"></param>
        /// <remarks></remarks>
        public static IEnumerable<DiagnosisAccess> AddDiagnosisAccess(XmlElement authenticationNode, IPAddress ip, string comment)
        {
            ArgumentValidation.CheckNull(nameof(authenticationNode), authenticationNode);
            ArgumentValidation.CheckNull(nameof(ip), ip);

            XmlElement diagnosisAccessesNode = XmlUtil.EnsureElement(authenticationNode, nameof(DiagnosisAccesses));
            List<DiagnosisAccess> diagnosisAccesses = DiagnosisAccess.Parse(diagnosisAccessesNode);
            if (diagnosisAccesses.Any(diagnosisAccess => diagnosisAccess.Ip == ip.ToString()))
            {
                // IP已存在，跳过
                return diagnosisAccesses;
            }

            DiagnosisAccess diagnosisAccess = new DiagnosisAccess() { Ip = ip.ToString(), Comment = comment, CreatingAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") };
            diagnosisAccesses.Add(diagnosisAccess);

            XmlElement diagnosisAccessNode = XmlUtil.CreateChildElement(diagnosisAccessesNode, nameof(DiagnosisAccess));
            XmlUtil.SetAttribute(diagnosisAccessNode, nameof(DiagnosisAccess.Ip), diagnosisAccess.Ip.ToString());
            if (!string.IsNullOrEmpty(diagnosisAccess.Comment))
            {
                XmlUtil.SetAttribute(diagnosisAccessNode, nameof(DiagnosisAccess.Comment), diagnosisAccess.Comment);
            }
            XmlUtil.SetAttribute(diagnosisAccessNode, nameof(DiagnosisAccess.CreatingAt), diagnosisAccess.CreatingAt);

            return diagnosisAccesses;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="authenticationNode"></param>
        /// <param name="ip"></param>
        /// <remarks></remarks>
        public static void DeleteDiagnosisAccess(XmlElement authenticationNode, IPAddress ip)
        {
            ArgumentValidation.CheckNull(nameof(authenticationNode), authenticationNode);
            ArgumentValidation.CheckNull(nameof(ip), ip);

            XmlElement diagnosisAccessesNode = XmlUtil.EnsureElement(authenticationNode, nameof(DiagnosisAccesses));

            List<DiagnosisAccess> diagnosisAccesses = DiagnosisAccess.Parse(diagnosisAccessesNode);
            if (!diagnosisAccesses.Any(diagnosisAccess => diagnosisAccess.Ip == ip.ToString()))
            {
                // IP不存在，跳过
                return;
            }

            var deleteNodes = new List<XmlNode>();
            string ipString = ip.ToString();
            foreach (XmlNode childNode in diagnosisAccessesNode.ChildNodes)
            {
                if (ipString == XmlUtil.ReadAttr(childNode, nameof(DiagnosisAccess.Ip)))
                {
                    deleteNodes.Add(childNode);
                }
            }

            foreach (XmlNode childNode in deleteNodes)
            {
                diagnosisAccessesNode.RemoveChild(childNode);
            }
        }
    }
}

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
using System.Text.Json.Nodes;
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
        /// <param name="jsonAuthentication"></param>
        /// <returns></returns>
        public static IEnumerable<DiagnosisAccess> GetAllDiagnosisAccesses(JsonObject jsonAuthentication)
        {
            ArgumentValidation.CheckNull(nameof(jsonAuthentication), jsonAuthentication);
            if (jsonAuthentication.ContainsKey(nameof(DiagnosisAccesses)))
            {
                JsonArray jsonDiagnosisAccesses = jsonAuthentication[nameof(DiagnosisAccesses)].AsArray();
                return DiagnosisAccess.Parse(jsonDiagnosisAccesses);
            }
            return new List<DiagnosisAccess>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonAuthentication"></param>
        /// <param name="ip"></param>
        /// <param name="comment"></param>
        /// <remarks></remarks>
        public static IEnumerable<DiagnosisAccess> AddDiagnosisAccess(JsonObject jsonAuthentication, IPAddress ip, string comment)
        {
            ArgumentValidation.CheckNull(nameof(jsonAuthentication), jsonAuthentication);
            ArgumentValidation.CheckNull(nameof(ip), ip);

            JsonArray jsonDiagnosisAccesses;
            if (jsonAuthentication.ContainsKey(nameof(DiagnosisAccesses)))
            {
                jsonDiagnosisAccesses = jsonAuthentication[nameof(DiagnosisAccesses)].AsArray();
            }
            else
            {
                jsonDiagnosisAccesses = new JsonArray();
                jsonAuthentication.Add(nameof(DiagnosisAccesses), jsonDiagnosisAccesses);
            }

            List<DiagnosisAccess> diagnosisAccesses = DiagnosisAccess.Parse(jsonDiagnosisAccesses);
            if (diagnosisAccesses.Any(diagnosisAccess => diagnosisAccess.Ip == ip.ToString()))
            {
                // IP已存在，跳过
                return diagnosisAccesses;
            }

            DiagnosisAccess diagnosisAccess = new DiagnosisAccess() { Ip = ip.ToString(), Comment = comment, CreatingAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") };
            diagnosisAccesses.Add(diagnosisAccess);

            JsonObject jsonDiagnosisAccess = new JsonObject();
            jsonDiagnosisAccesses.Add(jsonDiagnosisAccess);
            jsonDiagnosisAccess[nameof(DiagnosisAccess.Ip)] = diagnosisAccess.Ip.ToString();
            if (!string.IsNullOrEmpty(diagnosisAccess.Comment))
            {
                jsonDiagnosisAccess[nameof(DiagnosisAccess.Comment)] = diagnosisAccess.Comment;
            }
            jsonDiagnosisAccess[nameof(DiagnosisAccess.CreatingAt)] = diagnosisAccess.CreatingAt;

            return diagnosisAccesses;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonAuthentication"></param>
        /// <param name="ip"></param>
        /// <remarks></remarks>
        public static void DeleteDiagnosisAccess(JsonObject jsonAuthentication, IPAddress ip)
        {
            ArgumentValidation.CheckNull(nameof(jsonAuthentication), jsonAuthentication);
            ArgumentValidation.CheckNull(nameof(ip), ip);

            if (!jsonAuthentication.ContainsKey(nameof(DiagnosisAccesses)))
            {
                return;
            }

            JsonArray jsonDiagnosisAccesses = jsonAuthentication[nameof(DiagnosisAccesses)].AsArray();
            List<DiagnosisAccess> diagnosisAccesses = DiagnosisAccess.Parse(jsonDiagnosisAccesses);
            if (!diagnosisAccesses.Any(diagnosisAccess => diagnosisAccess.Ip == ip.ToString()))
            {
                // IP不存在，跳过
                return;
            }

            var deleteNodes = new List<JsonObject>();
            string ipString = ip.ToString();
            foreach (JsonObject childNode in jsonDiagnosisAccesses)
            {
                if (ipString == childNode[nameof(DiagnosisAccess.Ip)].GetValue<string>())
                {
                    deleteNodes.Add(childNode);
                }
            }

            foreach (JsonObject childNode in deleteNodes)
            {
                jsonDiagnosisAccesses.Remove(childNode);
            }
        }
    }
}

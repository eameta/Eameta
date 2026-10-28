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
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DiagnosisAccess
    {
        /// <summary>
        /// 
        /// </summary>
        public DiagnosisAccess()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public string Ip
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
        public string CreatingAt
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="jsonRoot"></param>
        /// <returns></returns>
        public static List<DiagnosisAccess> Parse(JsonNode jsonRoot)
        {
            List<DiagnosisAccess> list = new List<DiagnosisAccess>();
            HashSet<string> ips = new HashSet<string>();

            if (jsonRoot == null)
            {
                return list;
            }

            foreach (JsonObject childNode in jsonRoot.AsArray())
            {
                if (!childNode.ContainsKey(nameof(Ip)))
                {
                    continue;
                }

                try
                {
                    string ipString = childNode[nameof(Ip)].GetValue<string>();
                    IPAddress ip = IPAddress.Parse(ipString);
                    ipString = ip.ToString();
                    if (ips.Contains(ipString))
                    {
                        continue;
                    }

                    list.Add(new DiagnosisAccess()
                    {
                        Ip = ipString,
                        Comment = childNode[nameof(Comment)].GetValue<string>(),
                        CreatingAt = childNode[nameof(CreatingAt)].GetValue<string>()
                    });
                    ips.Add(ipString);
                }
                catch
                {
                    continue;
                }
            }

            return list;
        }
    }
}

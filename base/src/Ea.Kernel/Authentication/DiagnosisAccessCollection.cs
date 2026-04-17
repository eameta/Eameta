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
using System.Threading.Tasks;
using System.Xml;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DiagnosisAccessCollection : ICollection<DiagnosisAccess>, IEnumerable<DiagnosisAccess>
    {
        private readonly Dictionary<string, DiagnosisAccess> dict = new();

        /// <summary>
        /// 
        /// </summary>
        public DiagnosisAccessCollection()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlNode"></param>
        internal DiagnosisAccessCollection(XmlNode xmlNode)
        {
            if (xmlNode == null)
            {
                return;
            }

            foreach(XmlNode childNode in xmlNode.SelectNodes(nameof(DiagnosisAccess)))
            {
                string ipString = XmlUtil.ReadAttr(childNode, nameof(DiagnosisAccess.Ip), null);
                if (string.IsNullOrEmpty(ipString))
                {
                    continue;
                }

                try
                {
                    IPAddress ip = IPAddress.Parse(ipString);
                    if (Contains(ip.ToString()))
                    {
                        continue;
                    }

                    dict.Add(ip.ToString(),
                        new DiagnosisAccess()
                        {
                            Ip = ip.ToString(),
                            Comment = XmlUtil.ReadAttr(childNode, nameof(DiagnosisAccess.Comment), null),
                            CreatingAt = XmlUtil.ReadAttr(childNode, nameof(DiagnosisAccess.CreatingAt), null)
                        });
                }
                catch
                {
                    continue;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return dict.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(DiagnosisAccess item)
        {
            if (item == null || string.IsNullOrEmpty(item.Ip) || Contains(item.Ip))
            {
                return;
            }
            dict.Add(item.Ip, item);
        }

        /// <summary>
        /// 配置绑定器需要此方法
        /// </summary>
        /// <param name="items"></param>
        internal void AddRange(IEnumerable<DiagnosisAccess> items)
        {
            if (items == null)
            {
                return;
            }

            foreach (var item in items)
            {
                Add(item);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ip"></param>
        /// <returns></returns>
        public bool Contains(IPAddress ip)
        {
            ArgumentValidation.CheckNull(nameof(ip), ip);
            return dict.ContainsKey(ip.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ipString"></param>
        /// <returns></returns>
        public bool Contains(string ipString)
        {
            ArgumentValidation.CheckEmpty(nameof(ipString), ipString);
            return dict.ContainsKey(ipString);
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsReadOnly => false;

        /// <summary>
        /// 
        /// </summary>
        public void Clear() => dict.Clear();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool Contains(DiagnosisAccess item) => item != null && dict.ContainsKey(item.Ip);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="array"></param>
        /// <param name="arrayIndex"></param>
        public void CopyTo(DiagnosisAccess[] array, int arrayIndex) => dict.Values.CopyTo(array, arrayIndex);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public bool Remove(DiagnosisAccess item) => item != null && dict.Remove(item.Ip);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<DiagnosisAccess> IEnumerable<DiagnosisAccess>.GetEnumerator()
        {
            return dict.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dict.Values.GetEnumerator();
        }
    }
}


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
using System.Net;
using System.Text;
using System.Xml;

namespace Ea.Authentication.Configuration
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class DesignAccessItem
    {
        private string inspectString;

        /// <summary>
        /// 
        /// </summary>
        public DesignAccessItem()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rootNode"></param>
        /// <param name="logger"></param>
        internal DesignAccessItem(XmlNode rootNode, ILogger logger)
        {
#if DEBUG
            Debug.AssertIsNotNull(rootNode);
#endif

            string beginIpString = XmlUtil.ReadAttr(rootNode, nameof(BeginIp), null);
            try
            {
                BeginIp = IPAddress.Parse(beginIpString);
            }
            catch (Exception ex)
            {
                BeginIp = IPAddress.None;
                logger.Error(string.Format("XmlNode \"{0}\" Value \"{1}\" Format Error.", XmlUtil.GetXPath(rootNode, "@" + nameof(BeginIp)), beginIpString), ex);
                // 开始IP必填，不正确则抛异常
                throw;
            }

            string endIpString = XmlUtil.ReadAttr(rootNode, nameof(EndIp), null);
            if (string.IsNullOrEmpty(endIpString))
            {
                EndIp = BeginIp;
            }
            else
            {
                try
                {
                    EndIp = IPAddress.Parse(endIpString);
                }
                catch (Exception ex)
                {
                    EndIp = IPAddress.None;
                    logger.Error(string.Format("XmlNode \"{0}\" Value \"{1}\" Format Error.", XmlUtil.GetXPath(rootNode, "@" + nameof(EndIp)), endIpString), ex);
                }
            }

            Comment = XmlUtil.ReadAttr(rootNode, nameof(Comment), null);

            string creatingAtString = XmlUtil.ReadAttr(rootNode, nameof(CreatingAt), null);
            if (!string.IsNullOrEmpty(creatingAtString))
            {
                try
                {
                    CreatingAt = Plain.DeserializeDateTime(creatingAtString);
                }
                catch (Exception ex)
                {
                    logger.Error(string.Format("XmlNode \"{0}\" Value \"{1}\" Format Error.", XmlUtil.GetXPath(rootNode, "@" + nameof(CreatingAt)), creatingAtString), ex);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string BuildInspect()
        {
            if (BeginIp == EndIp)
            {
                return BeginIp.ToString();
            }

            return string.Concat(BeginIp, " - ", EndIp);
        }

        /// <summary>
        /// 
        /// </summary>
        public IPAddress BeginIp
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public IPAddress EndIp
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
        public DateTime CreatingAt
        {
            get;
            set;
        } = DateTime.Now;

        /// <summary>
        /// 
        /// </summary>
        public string Inspect
        {
            get { return inspectString ??= BuildInspect(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public bool Include(IPAddress address)
        {
            if (address == null || BeginIp == null)
            {
                return false;
            }

            return IpUtil.Include(address, BeginIp, EndIp);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parentNode"></param>
        internal void Serialize(IRunningContext runningContext, XmlNode parentNode)
        {
            XmlNode rootNode = XmlUtil.CreateChildElement(parentNode, nameof(DesignAccessItem));
            if (BeginIp != null)
            {
                XmlUtil.AddAttribute(rootNode, nameof(BeginIp), BeginIp.ToString());
            }
            if (EndIp != null)
            {
                XmlUtil.AddAttribute(rootNode, nameof(EndIp), EndIp.ToString());
            }

            if (!string.IsNullOrEmpty(Comment))
            {
                XmlUtil.AddAttribute(rootNode, nameof(Comment), Comment);
            }

            XmlUtil.AddAttribute(rootNode, nameof(CreatingAt), Plain.Serialize(CreatingAt));
        }
    }
}

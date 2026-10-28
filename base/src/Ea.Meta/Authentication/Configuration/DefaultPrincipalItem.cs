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
using System.Net;
using System.Reflection;
using System.Xml;
using Ea.Data;

namespace Ea.Authentication.Configuration
{
    /// <summary>
    /// 缺省身份（未登录时，来自指定IP的请求自动以指定登录账号身份进入）
    /// </summary>
    public sealed class DefaultPrincipalItem
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        public const string NODE_NAME = "DefaultPrincipalItem";

        private string inspectString;

        /// <summary>
        /// 缺省身份
        /// </summary>
        public DefaultPrincipalItem()
        {
        }

        /// <summary>
        /// 缺省身份
        /// </summary>
        /// <param name="rootNode"></param>
        /// <param name="logger"></param>
        internal DefaultPrincipalItem(XmlNode rootNode, ILogger logger)
        {
            ArgumentValidation.CheckNull(nameof(rootNode), rootNode);
            ArgumentValidation.CheckNull(nameof(logger), logger);

            // 登录账号（必填，不正确则抛异常，由上层忽略该项）
            string loginableIdString = XmlUtil.ReadAttr(rootNode, nameof(LoginableId), null);
            Comb loginableId;
            if (string.IsNullOrEmpty(loginableIdString) || !Plain.TryDeserialize(loginableIdString, out loginableId) || loginableId.IsEmpty)
            {
                logger.Error(string.Format("XmlNode \"{0}\" Value \"{1}\" Format Error.", XmlUtil.GetXPath(rootNode, "@" + nameof(LoginableId)), loginableIdString));
                throw new ArgumentException($"登录账号“{loginableIdString}”不符合要求。");
            }
            LoginableId = loginableId;

            // 开始IP（必填，不正确则抛异常，由上层忽略该项）
            string beginIpString = XmlUtil.ReadAttr(rootNode, nameof(BeginIp), null);
            try
            {
                BeginIp = IPAddress.Parse(beginIpString);
            }
            catch (Exception ex)
            {
                BeginIp = IPAddress.None;
                logger.Error(string.Format("XmlNode \"{0}\" Value \"{1}\" Format Error.", XmlUtil.GetXPath(rootNode, "@" + nameof(BeginIp)), beginIpString), ex);
                throw;
            }

            // 结束IP（可空，为空表示单个IP）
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
        /// 登录账号标识
        /// </summary>
        public Comb LoginableId
        {
            get;
            set;
        }

        /// <summary>
        /// 开始IP
        /// </summary>
        public IPAddress BeginIp
        {
            get;
            set;
        }

        /// <summary>
        /// 结束IP（与开始IP相同表示单个IP）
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
        /// <returns></returns>
        private string BuildInspect()
        {
            if (BeginIp == null || BeginIp.Equals(IPAddress.None))
            {
                return string.Empty;
            }

            if (EndIp == null || EndIp.Equals(IPAddress.None) || EndIp.Equals(BeginIp))
            {
                return BeginIp.ToString();
            }

            return string.Concat(BeginIp, " - ", EndIp);
        }

        /// <summary>
        /// 指定IP是否属于本项的IP范围
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public bool Include(IPAddress address)
        {
            if (address == null || BeginIp == null || BeginIp.Equals(IPAddress.None))
            {
                return false;
            }

            // 结束IP缺失或非法时按单个IP处理
            IPAddress endIp = (EndIp == null || EndIp.Equals(IPAddress.None)) ? null : EndIp;
            return IpUtil.Include(address, BeginIp, endIp);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetLoginableName(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            if (LoginableId.IsEmpty)
            {
                return LoginableId.ToString();
            }

            if (BentitySpec.Get<LoginableBentitySpec>(runningContext).TryGet(runningContext, LoginableId, out string loginName))
            {
                return loginName;
            }

            return LoginableId.ToString();
        }

        /// <summary>
        /// 以本项的登录账号登录并获取会话（登录账号不存在等业务异常时返回null）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="client"></param>
        /// <param name="ip"></param>
        /// <param name="isLocal"></param>
        /// <returns></returns>
        public Identity CreateIdentity(IRunningContext runningContext, IClient client, IPAddress ip, bool isLocal)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(client), client);

            if (LoginableId.IsEmpty)
            {
                return null;
            }

            try
            {
                // 不强制新登录（已有会话则复用）；缺省身份视为已认证
                return runningContext.Service<IIdentityService>().Login(runningContext, LoginableId, client, null, true, false, ip, isLocal);
            }
            catch (EaException ex)
            {
                // 登录账号不存在（或已被删除）等业务异常：忽略本次缺省身份
                Logger.Error($"Create identity by default principal \"{LoginableId}\" error.", ex);
                return null;
            }
        }

        /// <summary>
        /// 以本项的登录账号构造“幽灵身份”（未登录时以免登录身份进入的一种形态）：
        /// <para>
        /// 只按本项的登录账号解析出登录账号标识与用户来组装身份，<b>不创建、也不复用平台会话</b>，
        /// 因此不写库、不产生会话标识，仅本次请求有效（逐请求按IP判定）；
        /// 登录账号不存在（或已被删除）等情况下返回 null。
        /// </para>
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="client"></param>
        /// <param name="ip"></param>
        /// <param name="isLocal"></param>
        /// <returns></returns>
        public Identity CreateGhostIdentity(IRunningContext runningContext, IClient client, IPAddress ip, bool isLocal)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(client), client);

            if (LoginableId.IsEmpty)
            {
                return null;
            }

            try
            {
                // 登录账号解析口径与 IIdentityService.Login 保持一致
                LoginableBentitySpec loginableBentitySpec = BentitySpec.Get<LoginableBentitySpec>(runningContext);
                Edata loginableData;
                if (!loginableBentitySpec.TryGet(runningContext, LoginableId, out loginableData))
                {
                    // 登录账号不存在（或已被删除）：忽略本次缺省身份
                    return null;
                }

                // 会话标识留空，表示没有（也不建立）平台会话；身份视为已认证，与本项不强制新登录的语义一致
                Identity identity = new Identity(
                    DataKey.Empty,
                    new DataKey(loginableBentitySpec.Bentity.Entity.Sn, LoginableId),
                    loginableData.GetDataKey(loginableBentitySpec.UserBfield.EntityBicite),
                    client,
                    string.Empty,
                    true);
                identity.LoginName = loginableData.GetString(loginableBentitySpec.LoginNameBfield.EntityFieldName);
                identity.Ip = ip;
                identity.IsLocal = isLocal;

                return identity;
            }
            catch (EaException ex)
            {
                // 登录账号不存在（或已被删除）等业务异常：忽略本次缺省身份
                Logger.Error($"Create ghost identity by default principal \"{LoginableId}\" error.", ex);
                return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parentNode"></param>
        internal void Serialize(IRunningContext runningContext, XmlNode parentNode)
        {
            XmlNode rootNode = XmlUtil.CreateChildElement(parentNode, nameof(DefaultPrincipalItem));

            XmlUtil.AddAttribute(rootNode, nameof(LoginableId), Plain.Serialize(LoginableId));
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

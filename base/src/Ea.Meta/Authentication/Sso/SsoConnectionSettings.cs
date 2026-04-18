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

using Ea.Customization;
using Ea.Data;
using Ea.Expressive;
using Ea.Security;
using Ea.Xml;
using Org.BouncyCastle.Asn1.IsisMtt.X509;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.Tsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication.Sso
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [Guid("ca3b9303-5061-4dd8-9fb5-fcbac3f6cb7c")] //03933bca6150d84d9fb5fcbac3f6cb7c
    public sealed class SsoConnectionSettings : Custom
    {
        /// <summary>
        /// 是否可用
        /// </summary>
        public bool Available
        {
            get { return !string.IsNullOrEmpty(ServerAddress) && !ClientId.IsEmpty; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string ServerAddress
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb ClientId
        {
            get;
            set;
        }

        /// <summary>
        /// 签名密钥
        /// </summary>
        public string SignKey
        {
            get;
            set;
        }

        /// <summary>
        /// 签名类型
        /// </summary>
        public HashType SignType
        {
            get;
            set;
        }

        /// <summary>
        /// 消息加密秘钥
        /// </summary>
        public string SecretKey
        {
            get;
            set;
        }

        /// <summary>
        /// 匹配方式
        /// </summary>
        public SsoInfoMatchMethod MatchMethod
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ssoInfo"></param>
        /// <returns></returns>
        public Edata MatchLoginable(SsoInfo ssoInfo)
        {
            using (IRunningContext runningContext = Kernel.CreateRunningContext("单点登录匹配"))
            {
                LoginableBentitySpec bentitySpec = BentitySpec.Get<LoginableBentitySpec>(runningContext);

                ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(bentitySpec.EntityName);
                switch (MatchMethod)
                {
                    case SsoInfoMatchMethod.LoginName:
                        criteria.Add(VariableExpression.Eq(bentitySpec.LoginNameBfield.EntityFieldName, ssoInfo.LoginName));
                        break;

                    case SsoInfoMatchMethod.SsoId:
                        if (string.IsNullOrEmpty(ssoInfo.SsoId))
                        {
                            throw new AuthenticationException("没有设置SsoId。");
                        }
                        criteria.Add(VariableExpression.Eq(bentitySpec.SsoIdBfield.EntityFieldName, ssoInfo.SsoId));
                        break;

                    default:
                        throw new AuthenticationException("请正确设置单点登录连接设置，当前设置的匹配模式不正确。");
                }
                return criteria.UniqueResult();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="settings"></param>
        /// <returns></returns>
        public static bool TryGetCurrent(IRunningContext runningContext, out SsoConnectionSettings settings)
        {
            return CustomUtil.TryGet<SsoConnectionSettings>(runningContext, out settings);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static SsoConnectionSettings GetCurrent(IRunningContext runningContext)
        {
            if (CustomUtil.TryGet<SsoConnectionSettings>(runningContext, out SsoConnectionSettings settings))
            {
                return settings;
            }
            throw new AuthenticationException("没有配置单点登录");
        }
    }
}

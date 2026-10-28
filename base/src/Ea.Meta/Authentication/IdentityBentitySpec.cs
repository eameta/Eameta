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

using Ea.Authentication.Configuration;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Field;
using Ea.Data.Spec;
using Ea.Properties;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Authentication
{
    /// <summary>
    /// 会话表规格
    /// </summary>
    [BentityDescription(UniqueBfields = new string[]
    {
        nameof(LoginableBfieldName),
        nameof(UserBfieldName),
        nameof(ClientKeyBfieldName),
        nameof(AppendixKeyBfieldName)
    })]
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("6e576d03-a43e-4bc7-8f45-82990d44564e")] //036d576e3ea4c74b8f4582990d44564e
    public sealed class IdentityBentitySpec : AbstractIdentityBentitySpec
    {
        private ClientManager clientManager;
        DataItemResource runningDataItemResource;

        #region 离线

        /// <summary>
        /// 离线
        /// </summary>
        public string IsOfflineBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 离线
        /// </summary>
        [XmlIgnore]
        [BooleanBfieldDescription(TrueColor = UI.ColorType.Secondary, FalseColor = UI.ColorType.Success, UsualMeaning = BooleanMeaning.OfflineOnline)]
        public BooleanBfield IsOfflineBfield
        {
            get;
            private set;
        }

        #endregion

        /// <summary>
        /// 登录后估值常用数据项资源
        /// </summary>
        public DataItemResource RunningDataItemResource
        {
            get => runningDataItemResource ??= CreateRunningDataItemResource();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private DataItemResource CreateRunningDataItemResource()
        {
            return DataItemResource.Create<Edata>(false, Id, nameof(Identity), nameof(Identity))
                .AddSpecs(Bentity.ToSpecs())
                .AddSpec(typeof(DataItemResourceEnvironmental), DataItemResourceEnvironmental.Instance)
                .AddDisplayName((_) => Resources.TypeRes_Ea_Authentication_IdentityBentitySpec_RunningDataItemResource);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            clientManager = ClientManager.GetInstance(runningContext.Kernel);
        }

        /// <summary>
        /// 
        /// </summary>
        public ClientManager ClientManager
        {
            get => clientManager;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public Identity Create(Edata data)
        {
            ArgumentValidation.CheckNull(nameof(data), data);

            return new Identity(data.DataKey,
                data.GetDataKey(LoginableBfield.EntitySicite),
                data.GetDataKey(UserBfield.EntityBicite),
                ClientManager.Get(data.GetString(ClientKeyBfield.EntityFieldName)),
                data.GetString(AppendixKeyBfield.EntityFieldName),
                data.GetBoolean(IsAuthenticatedBfield.EntityFieldName))
            {
                LoginName = data.GetString(LoginNameBfield.EntityFieldName),
                LoginAt = data.GetDateTimeOffset(LoginAtBfield.EntityFieldName),
                ActiveAt = data.GetDateTimeOffset(ActiveAtBfield.EntityFieldName),
                ValidTime = data.GetDateTimeOffset(ValidTimeBfield.EntityFieldName)
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="identity"></param>
        /// <returns></returns>
        public Edata Create(IRunningContext runningContext, Identity identity, string loginName, IPAddress ip, bool isLocal)
        {
            ArgumentValidation.CheckNull(nameof(identity), identity);

            Edata data = Bentity.CreateNew(runningContext, identity.Id);
            data.SetDataKey(LoginableBfield.EntitySicite, identity.LoginableKey);
            data.SetDataKey(UserBfield.EntityBicite, identity.UserKey);
            data[ClientKeyBfield.EntityFieldName] = identity.Client.Key;
            data[AppendixKeyBfield.EntityFieldName] = identity.AppendixKey;
            data[IsAuthenticatedBfield.EntityFieldName] = identity.IsAuthenticated;
            data[ActiveAtBfield.EntityFieldName] = DateTimeUtil.Max(identity.ActiveAt, runningContext.StartingTimeOffset);
            data[ValidTimeBfield.EntityFieldName] = identity.ValidTime;

            data[LoginNameBfield.EntityFieldName] = loginName;
            data[IpBfield.EntityFieldName] = ip?.ToString();
            data[IsLocalBfield.EntityFieldName] = isLocal;

            data[LoginAtBfield.EntityFieldName] = runningContext.StartingTimeOffset;

            return data;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Principal;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Identity: IIdentity
    {
        private readonly string name;

        /// <summary>
        /// 
        /// </summary>
        public Identity()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="loginableKey"></param>
        /// <param name="loginName"></param>
        /// <param name="userKey"></param>
        public Identity(DataKey key, DataKey loginableKey, string loginName, DataKey userKey)
        {
            Key = key;
            LoginableKey = loginableKey;
            LoginName = loginName;
            UserKey = userKey;
            IsAuthenticated = true;
            name = key.IsEmpty ? string.Empty : Plain.Serialize(key.Id);
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get => Key.Id;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataKey Key
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb LoginableId
        {
            get => LoginableKey.Id;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataKey LoginableKey
        {
            get;
        }

        /// <summary>
        /// 登录名（可用于元数据日志记录等）
        /// </summary>
        public string LoginName
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataKey UserKey
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsAuthenticated
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public IClient Client
        {
            get;
            set;
        }

        /// <summary>
        /// 登录时间
        /// </summary>
        public DateTime LoginAt
        {
            get;
            set;
        } = DateTimeUtil.MinValue;

        /// <summary>
        /// 活动时间
        /// </summary>
        public DateTime ActiveTime
        {
            get;
            set;
        } = DateTimeUtil.MinValue;

        /// <summary>
        /// 有效时限
        /// </summary>
        public DateTime ValidTime
        {
            get;
            set;
        } = DateTimeUtil.MinValue;

        /// <summary>
        /// 保存时间(到数据库)
        /// </summary>
        public DateTime SavingAt
        {
            get;
            set;
        } = DateTimeUtil.MinValue;

        /// <summary>
        /// 
        /// </summary>
        string IIdentity.AuthenticationType
        {
            get { return "Ea"; }
        }

        /// <summary>
        /// 
        /// </summary>
        string IIdentity.Name
        {
            get { return name; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Inspect()
        {
            return String.Format("Id={0}, LoginableId={1}, UserKey={2}, IsAuthenticated={3}", Plain.Serialize(Id), Plain.Serialize(LoginableId), UserKey, IsAuthenticated);
        }
    }
}

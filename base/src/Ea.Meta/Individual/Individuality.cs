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

using Ea.Authorization;
using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Ea.Individual
{
    /// <summary>
    /// 个人习惯基类
    /// </summary>
    public abstract class Individuality
    {
        /// <summary>
        /// 用户标识
        /// </summary>
        [XmlIgnore]
        public DataKey UserKey
        {
            get;
            set;
        }

        /// <summary>
        /// 目标
        /// </summary>
        [XmlIgnore]
        public string Target
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            InitializeImpl(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void InitializeImpl(IRunningContext runningContext)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Save(IRunningContext runningContext)
        {
            runningContext.Service<IIndividualityService>().Save(runningContext, this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Delete(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            runningContext.Service<IIndividualityService>().Delete(runningContext, this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="target"></param>
        /// <param name="individuality"></param>
        /// <returns></returns>
        public static bool TryGet<T>(IRunningContext runningContext, string target, out T individuality) where T : Individuality, new()
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(target), target);
            Principal principal = Principal.Current;
            DataKey userKey;
            if (principal.Identity.UserKey.IsEmpty)
            {
                if (principal.Identity.IsAuthenticated)
                {
                    userKey = DataKey.Empty;
                }
                else
                {
                    individuality = default(T);
                    return false;
                }
            }
            else
            {
                userKey = principal.Identity.UserKey;
            }

            return runningContext.Service<IIndividualityService>().TryGet<T>(runningContext, userKey, target, out individuality);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="userKey"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        internal static string BuildCacheKey<T>(DataKey userKey, string target)
        {
            Comb typeId = Util.GetTypeFixedId(typeof(T));
            return $"{userKey},{target},{typeId}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userKey"></param>
        /// <param name="target"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        internal static string BuildCacheKey(DataKey userKey, string target, Type type)
        {
            Comb typeId = Util.GetTypeFixedId(type);
            return $"{userKey},{target},{typeId}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="typeId"></param>
        /// <param name="userKey"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        internal static Edata Load(IRunningContext runningContext, Comb typeId, DataKey userKey, string target)
        {
            IndividualityBentitySpec bentitySpec = BentitySpec.Get<IndividualityBentitySpec>(runningContext);
            return runningContext.Actuator<IDao>()
                .CreateCriteria(bentitySpec.EntityName, true)
                .Add(bentitySpec.UserBfield.EntityBicite.BuildEq(userKey))
                .Add(bentitySpec.TargetBfield.EntityField.BuildEq(target))
                .Add(bentitySpec.TypeIdBfield.EntityField.BuildEq(typeId))
                .First();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="typeId"></param>
        /// <param name="userKey"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        internal static void Delete(IRunningContext runningContext, Comb typeId, DataKey userKey, string target)
        {
            IndividualityBentitySpec bentitySpec = BentitySpec.Get<IndividualityBentitySpec>(runningContext);
            runningContext.Actuator<IDao>()
                .CreateCriteria(bentitySpec.EntityName, false)
                .Add(bentitySpec.UserBfield.EntityBicite.BuildEq(userKey))
                .Add(bentitySpec.TargetBfield.EntityField.BuildEq(target))
                .Add(bentitySpec.TypeIdBfield.EntityField.BuildEq(typeId))
                .Delete();
        }
    }
}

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

using Ea.Data;
using Ea.Data.Command;
using Ea.Data.Expressive;
using Ea.Data.Triggering;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authorization
{
    /// <summary>
    /// 用户角色关系来源表变化时，释放用户对应的角色用户关系
    /// </summary>
    abstract class AbstractUserRoleUserAlterTrigger : AbstractDataTrigger
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="template"></param>
        /// <param name="userRoleBentitySpec"></param>
        /// <param name="userRoleTransference"></param>
        /// <param name="dataStatus"></param>
        /// <param name="triggerStage"></param>
        protected AbstractUserRoleUserAlterTrigger(Comb template, UserRoleBentitySpec userRoleBentitySpec, UserRoleTransference userRoleTransference, DataStatus dataStatus, DataTriggerStage triggerStage)
            : base(userRoleTransference.Id.Xor(template), userRoleTransference.EntityName, dataStatus, userRoleTransference.ListenFields, triggerStage)
        {
            UserRoleBentitySpec = userRoleBentitySpec;
            UserRoleTransference = userRoleTransference;
            SourceMetaModel = userRoleBentitySpec;
        }

        /// <summary>
        /// 
        /// </summary>
        protected UserRoleBentitySpec UserRoleBentitySpec
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected UserRoleTransference UserRoleTransference
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void Trigger(IRunningContext runningContext, Edata data)
        {
            try
            {
                if (data.Status == DataStatus.New || data.Status == DataStatus.Existing)
                {
                    Edata endData = UserRoleTransference.RoleJoinSequence.InquiryFirst(runningContext, data, null);
                    DataKey roleKey = endData.GetDataKey(UserRoleTransference.RoleCite);

                    if (runningContext.Service<ISystemRoleService>().SystemRoles.TryGet(roleKey, out SystemRoles systemRoles))
                    {
                        if ((systemRoles & SystemRoles.Diagnosticians) > 0)
                        {
                            // 不允许在这里设置诊断者身份（诊断者身份只能在配置中设置或通过诊断白名单设置）
                            throw new UnauthorizedException($"不允许通过用户角色的方式设置{runningContext.GetString(SystemRoles.Diagnosticians)}身份。");
                        }
                    }
                }

                Release(runningContext, data);
                WriteAudit(data, Ea.Logging.AuditResult.Success, null);
            }
            catch (Exception ex)
            {
                WriteAudit(data, Ea.Logging.AuditResult.Failure, ex);
                throw;
            }
        }

        /// <summary>
        /// 写用户角色变更审核日志
        /// </summary>
        /// <param name="data"></param>
        /// <param name="result"></param>
        /// <param name="error"></param>
        private static void WriteAudit(Edata data, Ea.Logging.AuditResult result, Exception error)
        {
            try
            {
                Ea.Logging.AuditAction auditAction;
                switch (data.Status)
                {
                    case DataStatus.New:
                        auditAction = Ea.Logging.AuditAction.Create;
                        break;
                    case DataStatus.Deleting:
                        auditAction = Ea.Logging.AuditAction.Delete;
                        break;
                    default:
                        auditAction = Ea.Logging.AuditAction.Update;
                        break;
                }
                Ea.Logging.AuditEntry entry = Ea.Logging.AuditEntry.ForData(data.DataKey, auditAction, data.Status, 1,
                    $"UserRole={data.DataKey}" + (error == null ? String.Empty : $"; Error={error.Message}"));
                entry.Category = Ea.Logging.AuditCategory.Permission;
                entry.Client = Ea.Logging.AuditClient.Web;
                entry.Result = result;
                entry.TargetType = "UserRole";
                entry.TargetId = data.DataKey.Id.ToString();
                Log.GetLogger(typeof(AbstractUserRoleUserAlterTrigger)).Audit(entry);
            }
            catch
            {
                // 审核日志写入失败不影响用户角色变更
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected void Release(IRunningContext runningContext, Edata data)
        {
            DataKey userKey = UserRoleTransference.UserCite == null ? data.DataKey : data.GetDataKey(UserRoleTransference.UserCite);
            new UserRoleCalculator().ReleaseByUser(runningContext, userKey);
        }
    }
}

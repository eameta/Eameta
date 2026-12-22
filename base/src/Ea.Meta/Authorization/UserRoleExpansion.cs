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
using System.Linq;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 用户角色膨胀配置：选择一张无主键实体作为膨胀目标，并指定角色膨胀关系。
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c3f7a9e2-5d4b-4a8f-9e1c-6b2d8f0a7c41")]
    public sealed class UserRoleExpansion
    {
        private JoinSequence roleJoinSequence;

        /// <summary>
        /// 集合项标识
        /// </summary>
        public Comb Id
        {
            get;
            set;
        }

        /// <summary>
        /// 膨胀目标实体名（无主键实体）
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 可序列化的膨胀关系配置
        /// </summary>
        public string RoleJoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 初始化时解析出的关系序列
        /// </summary>
        [XmlIgnore]
        public JoinSequence RoleJoinSequence
        {
            get { return roleJoinSequence; }
        }

        /// <summary>
        /// 初始化并校验膨胀配置
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="userRoleSpec"></param>
        public void Initialize(IRunningContext runningContext, UserRoleBentitySpec userRoleSpec)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(userRoleSpec), userRoleSpec);

            string entityName = EntityName?.Trim();
            EntityName = entityName;
            if (string.IsNullOrEmpty(entityName))
            {
                throw new EaException(Resources.Ex_Ea_Authorization_UserRoleExpansion_EntityNameEmpty);
            }
            if (string.Equals(entityName, userRoleSpec.EntityName, StringComparison.OrdinalIgnoreCase))
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Authorization_UserRoleExpansion_SameAsUserRole, userRoleSpec.EntityName));
            }
            ValidateEntityNameUnique(userRoleSpec, entityName);

            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            if (!entityConfigurator.TryGet(entityName, out Entity target))
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Authorization_UserRoleExpansion_NotFound, entityName));
            }
            if (target.HasIdField)
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Authorization_UserRoleExpansion_MustBeNoId, entityName));
            }

            if (userRoleSpec.UserBfield == null || userRoleSpec.RoleBfield == null)
            {
                throw new EaException(Resources.Ex_Ea_Authorization_UserRoleExpansion_UserRoleFieldMissing);
            }

            ValidateBiciteField(target, userRoleSpec.UserBfield.EntityBicite, "用户");
            ValidateBiciteField(target, userRoleSpec.RoleBfield.EntityBicite, "角色");

            if (string.IsNullOrWhiteSpace(RoleJoinPrefix))
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Authorization_UserRoleExpansion_RoleJoinNotConfigured, entityName));
            }

            // 膨胀关系以 UserRole 表为起点：从 UserRole 的某一类角色出发，沿关系序列到达目标角色实体。
            roleJoinSequence = ParseRoleJoinSequence(runningContext, entityConfigurator, RoleJoinPrefix, userRoleSpec, entityName);
        }

        /// <summary>
        /// 校验同一用户角色规格下膨胀目标实体不重复
        /// </summary>
        /// <param name="userRoleSpec"></param>
        /// <param name="entityName"></param>
        private void ValidateEntityNameUnique(UserRoleBentitySpec userRoleSpec, string entityName)
        {
            foreach (UserRoleExpansion other in userRoleSpec.Expansions)
            {
                if (ReferenceEquals(other, this))
                {
                    continue;
                }
                string otherEntityName = other.EntityName?.Trim();
                if (string.Equals(otherEntityName, entityName, StringComparison.OrdinalIgnoreCase))
                {
                    throw new EaException(Formatter.String(Resources.Ex_Ea_Authorization_UserRoleExpansion_DuplicateEntityName, entityName));
                }
            }
        }

        /// <summary>
        /// 校验目标实体是否包含与用户角色表一致的用户/角色引用字段
        /// </summary>
        /// <param name="target"></param>
        /// <param name="bicite"></param>
        /// <param name="label"></param>
        private static void ValidateBiciteField(Entity target, EntityBicite bicite, string label)
        {
            if (bicite == null)
            {
                throw new EaException(Resources.Ex_Ea_Authorization_UserRoleExpansion_UserRoleFieldMissing);
            }

            string[] fieldNames = new string[] { bicite.LocalIdFieldName, bicite.LocalTargetFieldName };
            string[] sourceFieldNames = new string[]
            {
                bicite.LocalIdField != null ? bicite.LocalIdField.Name : null,
                bicite.LocalTargetField != null ? bicite.LocalTargetField.Name : null
            };
            for (int i = 0; i < fieldNames.Length; i++)
            {
                string fieldName = fieldNames[i];
                if (string.IsNullOrEmpty(fieldName) || !target.Fields.Any(field => field.Name == fieldName))
                {
                    throw new EaException(Formatter.String(Resources.Ex_Ea_Authorization_UserRoleExpansion_FieldMissing, target.Name, label, fieldName));
                }

                string sourceFieldName = sourceFieldNames[i];
                if (!string.IsNullOrEmpty(sourceFieldName) && sourceFieldName != fieldName)
                {
                    // 目标表字段必须与 UserRole 的字段结构一致；字段名不同时仍按字段类型进一步校验。
                }

                EntityField targetField = target.Fields.First(field => field.Name == fieldName);
                EntityField sourceField = i == 0 ? bicite.LocalIdField : bicite.LocalTargetField;
                if (sourceField != null && targetField.DataType.NetType != sourceField.DataType.NetType)
                {
                    throw new EaException(Formatter.String(Resources.Ex_Ea_Authorization_UserRoleExpansion_FieldTypeMismatch, target.Name, label, fieldName));
                }
            }
        }

        /// <summary>
        /// 从 UserRole 表解析膨胀关系，要求终点是角色实体
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityConfigurator"></param>
        /// <param name="roleJoinPrefix"></param>
        /// <param name="userRoleSpec"></param>
        /// <param name="targetEntityName"></param>
        /// <returns></returns>
        private static JoinSequence ParseRoleJoinSequence(IRunningContext runningContext, EntityConfigurator entityConfigurator, string roleJoinPrefix, UserRoleBentitySpec userRoleSpec, string targetEntityName)
        {
            JoinSequence sequence;
            try
            {
                sequence = JoinSequence.Parse(entityConfigurator, userRoleSpec.EntityName, roleJoinPrefix);
            }
            catch (Exception ex)
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Authorization_UserRoleExpansion_RoleJoinParseFailed, targetEntityName), ex);
            }

            if (sequence.IsEmpty)
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Authorization_UserRoleExpansion_RoleJoinEmpty, targetEntityName));
            }
            if (!sequence.EndEntity.ContainsTag(RoleEntityTag.NAME))
            {
                throw new EaException(Formatter.String(Resources.Ex_Ea_Authorization_UserRoleExpansion_RoleJoinEndNotRole, targetEntityName));
            }
            return sequence;
        }
    }
}

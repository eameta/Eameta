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
using Ea.Collections;
using Ea.Expressive;
using Ea.Meta;
using Ea.Properties;
using Ea.Text;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace Ea.Operational
{
    /// <summary>
    /// 操作基类
    /// </summary>
    [MetaModelRequires(typeof (Module), typeof(PurviewPoint))]
    [GuidAttribute("5422a303-a49b-4c76-9413-800525172f81")] //03a322549ba4764c9413800525172f81
    public abstract class Operation : PrimaryMetaModelWithDisplayNameCombIdentified, IByModule
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string META_PATH_ROOT = @"Operational\Operation";

        /// <summary>
        /// 
        /// </summary>
        const string SHORT_KEY_PREFIX = "op_";

        protected static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private Module module;
        private PurviewPoint purviewPoint;

        private MultilingualText fullDisplayName;

        /// <summary>
        /// 短键（面向AI暴露，隐藏真实操作Id;Id太长，费Token也不好记忆）
        /// </summary>
        public string ShortKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="handler"></param>
        /// <returns></returns>
        internal string EnsureShortKey(Predicate<string> handler)
        {
            if (!string.IsNullOrEmpty(ShortKey))
            {
                return ShortKey;
            }

            int counter = 0;
            const int Max = 100;
            do
            {
                if (++counter > Max)
                {
                    throw new CodeException($"{counter}次生成重复的随机短键。");
                }
                ShortKey = ShortKeyGenerator.Generate(SHORT_KEY_PREFIX);
            } while (handler(ShortKey));

            return ShortKey;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [XmlIgnore]
        public virtual MultilingualText FullDisplayName
        {
            get { return fullDisplayName ??= MultilingualText.JoinDot(Module.DisplayName, DisplayName); }
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual Comb ModuleId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Module Module
        {
            get { return module; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb PurviewPointId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public PurviewPoint PurviewPoint
        {
            get { return purviewPoint; }
        }

        /// <summary>
        /// 先决条件（静态）
        /// </summary>
        public Expression Precondition
        {
            get;
            set;
        }

        /// <summary>
        /// 作为API接口
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsApi
        {
            get;
            set;
        }

        /// <summary>
        /// 是否可授权（即是否可单独授权），默认为不可授权，归属模块权限
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsAuthorizable
        {
            get;
            set;
        }

        /// <summary>
        /// 获取权限描述，权限点、模块及单独授权
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetPurviewBrief(IRunningContext runningContext)
        {
            if (IsAuthorizable)
            {
                string isAuthorizableDisplayName = runningContext.Resource.GetPropertyString<Operation>(nameof(Operation.IsAuthorizable));
                if (PurviewPoint != null)
                {
                    return $"{PurviewPoint.GetDesigningDisplayName(runningContext)}|{isAuthorizableDisplayName}";
                }
                else
                {
                    return $"{Module.DisplayName.Get(runningContext)}|{isAuthorizableDisplayName}";
                }
            }
            else
            {
                if (PurviewPoint != null)
                {
                    return PurviewPoint.GetDesigningDisplayName(runningContext);
                }
                return Module.DisplayName.Get(runningContext);
            }
        }

        #region 权限验证

        /// <summary>
        /// 权限验证（静态验证）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        public bool Check(IRunningContext runningContext, bool silence)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return CheckImpl(runningContext, Principal.Current, silence);
        }

        /// <summary>
        /// 权限验证（静态验证）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principle"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        public bool Check(IRunningContext runningContext, Principal principle, bool silence)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(principle), principle);
            return CheckImpl(runningContext, principle, silence);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principle"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        protected virtual bool CheckImpl(IRunningContext runningContext, Principal principle, bool silence)
        {
            return CheckModule(runningContext, principle, silence)
                && CheckPurviewPoint(runningContext, principle, silence)
                && CheckOperation(runningContext, principle, silence)
                && CheckPrecondition(runningContext, principle, silence);
        }

        /// <summary>
        /// 检查模块权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principle"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        private bool CheckModule(IRunningContext runningContext, Principal principle, bool silence)
        {
            return Module.CheckInternal(runningContext, principle, silence);
        }

        /// <summary>
        /// 检查权限点权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principle"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        private bool CheckPurviewPoint(IRunningContext runningContext, Principal principle, bool silence)
        {
            if (PurviewPoint == null)
            {
                return true;
            }

            UserRight userRight = UserRight.Get(runningContext, principle);
            if (userRight.Check(PurviewPoint.Id))
            {
                return true;
            }
            return UnauthorizedException.ReturnOrThrow(silence, Resources.TypeRes_Ea_Operational_Operation_UnauthorizedMessage);
        }

        /// <summary>
        /// 检查操作自身的权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principle"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        private bool CheckOperation(IRunningContext runningContext, Principal principle, bool silence)
        {
            // 无需单独授权
            if (!IsAuthorizable)
            {
                return true;
            }

            UserRight userRight = UserRight.Get(runningContext, principle);
            if (userRight.Check(Id))
            {
                return true;
            }
            return UnauthorizedException.ReturnOrThrow(silence, Resources.TypeRes_Ea_Operational_Operation_UnauthorizedMessage);
        }

        /// <summary>
        /// 检查静态先决条件
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principle"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        private bool CheckPrecondition(IRunningContext runningContext, Principal principle, bool silence)
        {
            if (Expression.IsNullOrEmpty(Precondition))
            {
                return true;
            }

            if (Precondition.Evaluate<bool>(runningContext, ExpressionContext.Create(runningContext, ExpressionResource.Create(runningContext))))
            {
                return true;
            }

            return UnauthorizedException.ReturnOrThrow(silence, Resources.TypeRes_Ea_Operational_Operation_NotMeetPreconditionMessage);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual object[] ToSpecs()
        {
            return new object[] { this };
        }

        #region 模型方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        Comb IByModule.GetModuleId(IRunningContext runningContext)
        {
            return Module == null ? Module.Unknow.Id : Module.Id;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, Id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            Module currentModule = Module;
            if (currentModule == null && ModuleId != Comb.Empty)
            {
                currentModule = runningContext.Service<IModuleService>().Get(ModuleId);
            }
            return MetaUtil.CombineDisplayNames(currentModule != null ? currentModule.GetDesigningDisplayName(runningContext) : Plain.Serialize(ModuleId),
                DisplayName.Get(runningContext) ?? base.InnerGetDesigningDisplayName(runningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParsePrimaryDependantLevel(IRunningContext runningContext, IMetaModel targetModel)
        {
            (MetaModelDependentLevel level, IMetaModel model) = base.ParsePrimaryDependantLevel(runningContext, targetModel);
            if (level == MetaModelDependentLevel.Strong)
            {
                return (level, model);
            }

            if (MetaUtil.IsSameKey(targetModel, Module))
            {
                return (MaxDependentLevel(level, MetaModelDependentLevel.Breakable), this);
            }
            return (MetaModelDependentLevel.None, this);
        }

        #endregion

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (ModuleId == Comb.Empty)
            {
                module = GetDefaultModule(runningContext);
            }
            else
            {
                if (!runningContext.Service<IModuleService>().TryGet(ModuleId, out module))
                {
                    // 模块不存在，可能已被删除
                    Logger.WarnFormat("Module \"{0}\" is not exists.", ModuleId);
                    module = GetDefaultModule(runningContext);
                }
            }

            if (PurviewPointId != Comb.Empty)
            {
                if (!runningContext.Service<IPurviewPointService>().TryGet(PurviewPointId, out purviewPoint))
                {
                    // 权限点不存在，可能已被删除
                    Logger.WarnFormat("PurviewPoint \"{0}\" is not exists.", PurviewPointId);
                }
            }

            if (string.IsNullOrEmpty(ShortKey))
            {
                SetIncorrect("ShortKey为空");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual Module GetDefaultModule(IRunningContext runningContext)
        {
            return Module.Unknow;
        }

        /// <summary>
        /// 后初始化
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="operationService"></param>
        internal void PostInitialize(IRunningContext runningContext, IOperationService operationService)
        {
            PostInitializeImpl(runningContext, operationService);
        }

        /// <summary>
        /// 后初始化
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="operationService"></param>
        protected virtual void PostInitializeImpl(IRunningContext runningContext, IOperationService operationService)
        {
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override bool Correct(IRunningContext runningContext)
        {
            bool result = base.Correct(runningContext);
            if (string.IsNullOrEmpty(ShortKey))
            {
                ShortKey = EnsureShortKey(shortKey => runningContext.Service<IOperationService>().ContainsShortKey(shortKey));
                result = true;
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        protected override void ExportAiJsonMore(IRunningContext runningContext, Utf8JsonWriter writer)
        {
            base.ExportAiJsonMore(runningContext, writer);
            writer.WritePropertyName(nameof(Module));
            Module.WriteTypeLocalId(runningContext, writer);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static Comparison<Operation> CreateComparison(IRunningContext runningContext)
        {
            return CompareUtil.CreateComparison<Operation>(runningContext, Compare);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="operation1"></param>
        /// <param name="operation2"></param>
        /// <returns></returns>
        public static int Compare(IRunningContext runningContext, Operation operation1, Operation operation2)
        {
            int result = string.Compare(operation1.FullDisplayName.Get(runningContext), operation2.FullDisplayName.Get(runningContext), true, CultureInfo.CurrentUICulture);
            if (result != 0)
            {
                return result;
            }
            return string.Compare(operation1.MetaPath, operation2.MetaPath, true, CultureInfo.InvariantCulture);
        }
    }
}
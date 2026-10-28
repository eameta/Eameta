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
using Ea.Globalization;
using Ea.Properties;
using Ea.Text;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace Ea
{
    /// <summary>
    /// 模块
    /// </summary>
    [MetaModelRequires(typeof(ModuleGroup))]
    [XmlSerializable]
    [GuidAttribute("34d67403-8dcd-438a-810c-f08dc1e888fc")] //0374d634cd8d8a43810cf08dc1e888fc
    public sealed class Module : PrimaryMetaModelWithDisplayNameCombIdentified, IComparable, IComparable<Module>
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string META_PATH_ROOT = "Module";

        /// <summary>
        /// 
        /// </summary>
        const string SHORT_KEY_PREFIX = "m_";

        /// <summary>
        /// 未知模块
        /// </summary>
        public static readonly Module Unknow;

        /// <summary>
        /// 
        /// </summary>
        static Module()
        {
            Unknow = new Module(true);
        }

        private MetaMultilingualText displayName;
        private MultilingualText fullDisplayName;
        private ModuleGroup group;

        /// <summary>
        /// 
        /// </summary>
        public Module()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isUnknow"></param>
        private Module(bool isUnknow)
        {
            IsUnknow = isUnknow;
            displayName = new MetaMultilingualText(delegate(IRunningContext runningContext, CultureInfo culture) { return Resources.ResourceManager.GetString(nameof(Resources.TypeRes_Ea_Module_Unknow), culture); });
        }

        /// <summary>
        /// 
        /// </summary>
        public override Comb Id
        {
            get { return base.Id; }
            set
            {
                if (IsUnknow)
                {
                    return;
                }
                base.Id = value;
                ClearMetaPath();
            }
        }

        /// <summary>
        /// 顺序数
        /// </summary>
        public int Ordinal
        {
            get;
            set;
        }

        /// <summary>
        /// 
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
        public override MetaMultilingualText DisplayName
        {
            get { return displayName ??= new MetaMultilingualText(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [XmlIgnore]
        public MultilingualText FullDisplayName
        {
            get { return fullDisplayName ??= MultilingualText.JoinDot(Group.DisplayName, DisplayName); }
        }

        /// <summary>
        /// 是否是未知模块（内置特殊模块，用于归集失去所属模块的元模型）
        /// </summary>
        public bool IsUnknow
        {
            get;
            private set;
        }

        /// <summary>
        /// 所属组标识
        /// </summary>
        public Comb GroupId
        {
            get;
            set;
        }

        /// <summary>
        /// 所属组
        /// </summary>
        public ModuleGroup Group
        {
            get { return @group ?? ModuleGroup.Unknow; }
        }

        /// <summary>
        /// 免授权（即本模块无需授权，也不验证授权，但仍然会验证许可以及其它条件）
        /// </summary>
        public bool IsAuthorizingFree
        {
            get;
            set;
        }

        #region 权限验证

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        public bool Check(IRunningContext runningContext, Principal principal, bool silence)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(principal), principal);
            return CheckInternal(runningContext, principal, silence);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        internal bool CheckInternal(IRunningContext runningContext, Principal principal, bool silence)
        {
            return CheckLicence(runningContext, principal, silence)
                && (IsAuthorizingFree || CheckModule(runningContext, principal, silence));
        }

        /// <summary>
        /// 验证许可证权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        private bool CheckLicence(IRunningContext runningContext, Principal principal, bool silence)
        {
            return true;
        }

        /// <summary>
        /// 验证模块本身的权限
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="principal"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        private bool CheckModule(IRunningContext runningContext, Principal principal, bool silence)
        {
            // 从安全角度出发，未知模块默认为无权限。
            // 因为模块删除后，该模块的表单、操作和页面等都会自动归属到未知模块下。
            if (IsUnknow)
            {
                if (principal.IsInRole(SystemRoles.Administrators | SystemRoles.SuperAdministrators))
                {
                    return true;
                }
                return UnauthorizedException.ReturnOrThrow(silence, Formatter.String(Resources.TypeRes_Ea_Module_UnauthorizedMessage, DisplayName.Get(runningContext)));
            }

            UserRight userRight = UserRight.Get(runningContext, principal);
            if (userRight.Check(Id))
            {
                return true;
            }
            return UnauthorizedException.ReturnOrThrow(silence, Formatter.String(Resources.TypeRes_Ea_Module_UnauthorizedMessage, DisplayName.Get(runningContext)));
        }

        #endregion

        #region 模型相关方法

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, Plain.Serialize(Id));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return DisplayName.Get(runningContext) ?? base.InnerGetDesigningDisplayName(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void OnSetting(IRunningContext runningContext)
        {
            if (IsUnknow)
            {
                throw new NotSupportedException();
            }
        }

        #endregion

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            IModuleGroupService groupService = runningContext.Service<IModuleGroupService>();
            if (GroupId != Comb.Empty)
            {
                groupService.TryGet(GroupId, out group);
            }
            if (group == null)
            {
                group = ModuleGroup.Unknow;
            }

            if (string.IsNullOrEmpty(ShortKey))
            {
                SetIncorrect("ShortKey为空");
            }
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
                ShortKey = EnsureShortKey(shortKey => runningContext.Service<IModuleService>().ContainsShortKey(shortKey));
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
            writer.WritePropertyName(nameof(Group));
            Group.WriteTypeLocalId(runningContext, writer);
        }

        #region IComparable

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        int IComparable.CompareTo(object target)
        {
            if (target == null)
            {
                return 1;
            }

            if (target is Module targetModule)
            {
                int result = Comparer<ModuleGroup>.Default.Compare(Group, targetModule.Group);
                if (result != 0)
                {
                    return result;
                }

                result = Comparer<int>.Default.Compare(Ordinal, targetModule.Ordinal);
                if (result != 0)
                {
                    return result;
                }

                return Comparer<Comb>.Default.Compare(Id, targetModule.Id);
            }
            throw new ArgumentException($"Expected type is {GetType()}.");
        }

        #endregion

        #region IComparable<Module>

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public int CompareTo(Module target)
        {
            if (target == null)
            {
                return 1;
            }

            int result = Comparer<ModuleGroup>.Default.Compare(Group, target.Group);
            if (result != 0)
            {
                return result;
            }

            result = Comparer<int>.Default.Compare(Ordinal, target.Ordinal);
            if (result != 0)
            {
                return result;
            }
            return Comparer<Comb>.Default.Compare(Id, target.Id);
        }

        #endregion

        #region 帮助方法

        /// <summary>
        /// 获取筛选出的所有模块（已排序）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public static List<Module> GetSortedAll(IRunningContext runningContext, Predicate<Module> predicate)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(predicate), predicate);
            List<Module> modules = CUtil.Filter(runningContext.Service<IModuleService>().Modules, predicate);
            return modules;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static Comparison<Module> CreateComparison()
        {
            return Compare;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="module1"></param>
        /// <param name="module2"></param>
        /// <returns></returns>
        public static int Compare(Module module1, Module module2)
        {
            if (module1 == null)
            {
                if (module2 == null)
                {
                    return 0;
                }
                else
                {
                    return -1;
                }
            }
            else
            {
                return module1.CompareTo(module2);
            }
        }

        #endregion
    }
}
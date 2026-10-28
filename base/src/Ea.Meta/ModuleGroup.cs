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

using Ea.Collections;
using Ea.Globalization;
using Ea.Properties;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace Ea
{
    /// <summary>
    /// 模块组
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("33d67403-bab4-4aaf-83b2-37576b24c619")] //0374d633b4baaf4a83b237576b24c619
    public sealed class ModuleGroup: PrimaryMetaModelWithDisplayNameCombIdentified, IComparable, IComparable<ModuleGroup>
    {
        internal const string META_PATH_ROOT = "ModuleGroup";

        /// <summary>
        /// 未知模块组
        /// </summary>
        public static readonly ModuleGroup Unknow;
        
        /// <summary>
        /// 
        /// </summary>
        static ModuleGroup()
        {
            Unknow = new ModuleGroup(true) { Ordinal = int.MaxValue };
        }

        private readonly bool isUnknow;
        private Comb id;
        private MetaMultilingualText displayName;
        private int ordinal;

        /// <summary>
        /// 
        /// </summary>
        public ModuleGroup()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isUnknow"></param>
        private ModuleGroup(bool isUnknow)
        {
            this.isUnknow = isUnknow;
            displayName = new MetaMultilingualText(delegate(IRunningContext runningContext, CultureInfo culture) { return Resources.ResourceManager.GetString("TypeRes_Ea_ModuleGroup_Unknow", culture); });
        }

        /// <summary>
        /// 唯一标识
        /// </summary>
        public override Comb Id
        {
            get { return id; }
            set
            {
                if (isUnknow)
                {
                    return;
                }
                id = value;
                ClearMetaPath();
            }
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
        [XmlIgnoreValue(0)]
        public int Ordinal
        {
            get { return ordinal; }
            set { ordinal = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsUnknow
        {
            get { return isUnknow; }
        }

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
        /// <returns></returns>
        public List<Module> GetSortedModules(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return Module.GetSortedAll(runningContext, delegate(Module module) { return module.Group.Id == Id; });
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
            if (target is ModuleGroup targetMg)
            {
                int result = Comparer<int>.Default.Compare(Ordinal, targetMg.Ordinal);
                if (result != 0)
                {
                    return result;
                }

                return Comparer<Comb>.Default.Compare(Id, targetMg.Id);
            }
            throw new ArgumentException($"Expected type is {GetType()}.");
        }

        #endregion

        #region IComparable<ModuleGroup>

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public int CompareTo(ModuleGroup target)
        {
            if (target == null)
            {
                return 1;
            }

            int result = Comparer<int>.Default.Compare(Ordinal, target.Ordinal);
            if (result != 0)
            {
                return result;
            }
            return Comparer<Comb>.Default.Compare(Id, target.Id);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static Comparison<ModuleGroup> CreateComparison()
        {
            return Compare;
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="group1"></param>
        /// <param name="group2"></param>
        /// <returns></returns>
        public static int Compare(ModuleGroup group1, ModuleGroup group2)
        {
            if (group1 == null)
            {
                if (group2 == null)
                {
                    return 0;
                }
                else
                {
                    return -1;
                }
            }
            return group1.CompareTo(group2);
        }
    }
}

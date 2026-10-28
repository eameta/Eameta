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
using Ea.Web.Appearance;
using Ea.Web.Data.Appearance.Bentitial;
using System.Runtime.InteropServices;

namespace Ea.Web.Data.Appearance
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class BfieldAppearance<T> : BfieldAppearance where T : Bfield
    {
        /// <summary>
        /// 
        /// </summary>
        protected BfieldAppearance()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        protected BfieldAppearance(T bfield): base(bfield)
        {
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("6022a303-e16c-479c-aa8e-7bedf9dc6e45")] //03a322606ce19c47aa8e7bedf9dc6e45
    public abstract class BfieldAppearance: PrimaryMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH = $"{ApplicationAppearance.META_PATH_ROOT}{MetaUtil.PATH_SEPARATOR}Bfield";

        private string entityName;
        private string bfieldName;

        private Bfield bfield;

        /// <summary>
        /// 
        /// </summary>
        protected BfieldAppearance()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        protected BfieldAppearance(Bfield bfield)
        {
            entityName = bfield.Parent.EntityName;
            bfieldName = bfield.Name;
            this.bfield = bfield;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get { return entityName; }
            set { entityName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string BfieldName
        {
            get { return bfieldName; }
            set { bfieldName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Bfield Bfield
        {
            get { return bfield; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            bfield = runningContext.Service<IBentityService>().Get(EntityName).Get(BfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH, EntityName, BfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public static string GetMetaPathRoot(string entityName)
        {
            return MetaUtil.Combine(META_PATH, entityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        internal static BfieldAppearance Get(IRunningContext runningContext, Bfield bfield)
        {
            return runningContext.Service<IBfieldAppearanceService>().Get(bfield.Parent.EntityName, bfield.Name);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <param name="bfieldAppearance"></param>
        /// <returns></returns>
        internal static bool TryGet(IRunningContext runningContext, Bfield bfield, out BfieldAppearance bfieldAppearance)
        {
            return runningContext.Service<IBfieldAppearanceService>().TryGet(bfield.Parent.EntityName, bfield.Name, out bfieldAppearance);
        }
    }
}

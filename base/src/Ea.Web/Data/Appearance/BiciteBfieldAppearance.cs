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
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Xml;

namespace Ea.Web.Data.Appearance
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("ccd57403-81da-4bce-9d50-281632b2b982")] //0374d5ccda81ce4b9d50281632b2b982
    public sealed class BiciteBfieldAppearance : BfieldAppearance<AbstractBiciteBfield>
    {
        private ResponderKey defaultPopupResponderKey;

        /// <summary>
        /// 
        /// </summary>
        public BiciteBfieldAppearance()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        public BiciteBfieldAppearance(AbstractBiciteBfield bfield): base(bfield)
        {
        }

        /// <summary>
        /// 默认的弹出页面
        /// </summary>
        public ResponderKey DefaultPopupResponderKey
        {
            get { return defaultPopupResponderKey; }
            set { defaultPopupResponderKey = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public static BiciteBfieldAppearance GetBiciteBfieldAppearance(IRunningContext runningContext, AbstractBiciteBfield bfield)
        {
            return (BiciteBfieldAppearance) Get(runningContext, (Bfield) bfield);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <param name="biciteBfieldAppearance"></param>
        /// <returns></returns>
        public static bool TryGetBiciteBfieldAppearance(IRunningContext runningContext, AbstractSiciteBfield bfield, out BiciteBfieldAppearance biciteBfieldAppearance)
        {
            BfieldAppearance bfieldAppearance;
            if (TryGet(runningContext, bfield, out bfieldAppearance))
            {
                biciteBfieldAppearance = (BiciteBfieldAppearance) bfieldAppearance;
                return true;
            }

            biciteBfieldAppearance = null;
            return false;
        }
    }
}

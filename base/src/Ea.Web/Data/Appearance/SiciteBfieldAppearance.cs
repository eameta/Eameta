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
    [GuidAttribute("f5d67403-b231-481e-9395-dadd965c8bc8")] //0374d6f531b21e489395dadd965c8bc8
    public sealed class SiciteBfieldAppearance : BfieldAppearance<AbstractSiciteBfield>
    {

        /// <summary>
        /// 
        /// </summary>
        public SiciteBfieldAppearance()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        public SiciteBfieldAppearance(AbstractSiciteBfield bfield): base(bfield)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public static SiciteBfieldAppearance GetSiciteBfieldAppearance(IRunningContext runningContext, AbstractSiciteBfield bfield)
        {
            return (SiciteBfieldAppearance) Get(runningContext, (Bfield) bfield);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="bfield"></param>
        /// <param name="siciteBfieldAppearance"></param>
        /// <returns></returns>
        public static bool TryGetSiciteBfieldAppearance(IRunningContext runningContext, AbstractSiciteBfield bfield, out SiciteBfieldAppearance siciteBfieldAppearance)
        {
            BfieldAppearance bfieldAppearance;
            if (TryGet(runningContext, bfield, out bfieldAppearance))
            {
                siciteBfieldAppearance = (SiciteBfieldAppearance) bfieldAppearance;
                return true;
            }

            siciteBfieldAppearance = null;
            return false;
        }
    }
}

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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Acting
{
    /// <summary>
    /// 动作执行序列（分为多个阶段）
    /// </summary>
    [TypeAbbreviation(nameof(ActSequence))]
    public sealed class ActSequence
    {
        private readonly List<IAct> beforeMain = new List<IAct>();
        private readonly List<IAct> main = new List<IAct>();
        private readonly List<IAct> afterMain = new List<IAct>();

        /// <summary>
        /// 
        /// </summary>
        public IList<IAct> BeforeMain
        {
            get { return beforeMain.AsReadOnly(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<IAct> Main
        {
            get { return main.AsReadOnly(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<IAct> AfterMain
        {
            get { return afterMain.AsReadOnly(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="act"></param>
        /// <param name="stage"></param>
        public void Add(IAct act, ActSequenceStage stage)
        {
            ArgumentValidation.CheckNull("act", act);
            switch (stage)
            {
                case ActSequenceStage.Main:
                    main.Add(act);
                    break;

                case ActSequenceStage.AfterMain:
                    afterMain.Add(act);
                    break;

                case ActSequenceStage.BeforeMain:
                    beforeMain.Add(act);
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Execute(IRunningContext runningContext)
        {
            beforeMain.ForEach(act => act.Execute(runningContext));
            main.ForEach(act => act.Execute(runningContext));
            afterMain.ForEach(act => act.Execute(runningContext));
        }
    }
}

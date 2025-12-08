using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Acting
{
    /// <summary>
    /// 动作序列阶段
    /// </summary>
    public enum ActSequenceStage
    {
        /// <summary>
        /// 主动作前
        /// </summary>
        BeforeMain,
        /// <summary>
        /// 主动作
        /// </summary>
        Main,
        /// <summary>
        /// 主动作后
        /// </summary>
        AfterMain
    }
}

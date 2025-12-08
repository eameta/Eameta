using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// Dao任务接口，用于执行补充数据动作
    /// </summary>
    public interface IDaoTask
    {
        /// <summary>
        /// 任务标识
        /// </summary>
        string Key { get; }

        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="dao"></param>
        void Execute(IDao dao);
    }
}

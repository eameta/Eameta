using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Web.UI.Designable
{
    /// <summary>
    /// 自定义移动接口
    /// </summary>
    public interface ICustomMovement
    {
        /// <summary>
        /// 获取前一个位置的索引
        /// </summary>
        /// <returns></returns>
        int GetPreviousIndex();

        /// <summary>
        /// 获取后一个位置的索引
        /// </summary>
        /// <returns></returns>
        int GetNextIndex();

        /// <summary>
        /// 移动到目标索引处
        /// </summary>
        /// <param name="targetIndex"></param>
        void Move(int targetIndex);
    }
}

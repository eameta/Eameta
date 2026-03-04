namespace Ea.Data
{
	/// <summary>
	/// 数据的存在状态
	/// </summary>
	public enum DataStatus
	{
        /// <summary>
        /// 存在
        /// </summary>
        Existing = 0,
        /// <summary>
        /// 新增
        /// </summary>
		New = 1,
        /// <summary>
        /// 删除
        /// </summary>
        Deleting = 2
	}
}

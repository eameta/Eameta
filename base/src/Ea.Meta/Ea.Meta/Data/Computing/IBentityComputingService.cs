using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Data.Computing
{
    /// <summary>
    /// 表计算模型
    /// </summary>
    public interface IBentityComputingService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 获取全部表计算模型
        /// </summary>
        ICollection<BentityComputing> All { get; }

        /// <summary>
        /// 获取全部指定类型的计算模型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        IEnumerable<T> GetAll<T>();

        /// <summary>
        /// 获取指定实体的全部表计算模型
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        ICollection<BentityComputing> GetAllByEntity(string entityName);

        /// <summary>
        /// 获取指定实体的全部表计算模型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entityName"></param>
        /// <returns></returns>
        IEnumerable<T> GetAllByEntity<T>(string entityName) where T: BentityComputing;

        /// <summary>
        /// 尝试获取指定标识的表计算模型
        /// </summary>
        /// <param name="id"></param>
        /// <param name="computing"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out BentityComputing computing);

        /// <summary>
        /// 尝试获取指定表以及类型的目标表模型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entityName"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        bool TryGetTarget<T>(string entityName, out T target) where T : BentityComputingTarget;

        /// <summary>
        /// 获取指定表的所有目标表模型
        /// </summary>
        /// <param name="entityName"></param>
        /// <returns></returns>
        ICollection<BentityComputingTarget> GetTarges(string entityName);

        /// <summary>
        /// 获取指定标识的表计算模型
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        BentityComputing Get(Comb id);
    }
}

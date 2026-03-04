using System;
using System.Collections.Generic;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Meta;

namespace Ea.Operational
{
    /// <summary>
    /// 
    /// </summary>
    public interface IOperationService: IService, IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Operation Get(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="id"></param>
        /// <returns></returns>
        T Get<T>(Comb id) where T : Operation;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="operation"></param>
        /// <returns></returns>
        bool TryGet(Comb id, out Operation operation);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        IList<Operation> GetOperationsByModule(Comb moduleId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        IList<Operation> GetOperationsByGroup(Comb groupId);

        /// <summary>
        /// 
        /// </summary>
        /// <value> </value>
        ICollection<Operation> Operations { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        ICollection<Operation> GetOperations(ref PagingInfo pagingInfo);
    }
}

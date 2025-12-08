using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 数据全局修正器管理器
    /// </summary>
    public sealed class DataGlobalCorrectorManager
    {
        readonly Dictionary<Comb, IDataGlobalCorrector> idCorrectors = new Dictionary<Comb, IDataGlobalCorrector>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private DataGlobalCorrectorManager(Kernel kernel)
        {
            foreach (IDataGlobalCorrector corrector in kernel.Extension.SimpleClass(typeof(IDataGlobalCorrector)).CreateInstances<IDataGlobalCorrector>(kernel))
            {
                idCorrectors.Add(kernel.GetTypeId(corrector.GetType()), corrector);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeId"></param>
        /// <returns></returns>
        public IDataGlobalCorrector Get(Comb typeId)
        {
            try
            {
                return idCorrectors[typeId];
            }
            catch(KeyNotFoundException ex)
            {
                throw new CodeException(string.Format("Cannot found IDataGlobalCorrector by type-id: {0}.", typeId), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<IDataGlobalCorrector> AllCorrectors
        {
            get { return idCorrectors.Values; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public List<IDataGlobalCorrector> MatchAll(IRunningContext runningContext, string entityName)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(entityName), entityName);

            List<IDataGlobalCorrector> correctors = new List<IDataGlobalCorrector>();
            foreach(IDataGlobalCorrector corrector in idCorrectors.Values)
            {
                if (corrector.IsMatch(runningContext, entityName))
                {
                    correctors.Add(corrector);
                }
            }
            return correctors;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static DataGlobalCorrectorManager GetInstance(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<DataGlobalCorrectorManager>(() => new DataGlobalCorrectorManager(kernel));
        }
    }
}

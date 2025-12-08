using Ea.Data.Importable.Source;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Importable
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ImportPlanSourceHandlerFactory
    {
        private readonly List<ImportPlanSourceHandler> handlers = new List<ImportPlanSourceHandler>();
        private readonly Dictionary<string, ImportPlanSourceHandler> dictionary = new Dictionary<string, ImportPlanSourceHandler>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private ImportPlanSourceHandlerFactory(Kernel kernel)
        {
            foreach (ImportPlanSourceHandler handler in kernel.Extension.CreateInstances<ImportPlanSourceHandler>())
            {
                foreach (string extension in handler.Extensions)
                {
                    dictionary.Add(extension, handler);
                }
                handlers.Add(handler);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<ImportPlanSourceHandler> Handlers
        {
            get { return handlers; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="extension"></param>
        /// <returns></returns>
        public bool Contains(string extension)
        {
            return dictionary.ContainsKey(extension);
        }

        /// <summary>
        /// 根据扩展名查找处理器
        /// </summary>
        /// <param name="extension"></param>
        /// <returns></returns>
        public ImportPlanSourceHandler GetHandler(string extension)
        {
            try
            {
                return dictionary[extension];
            }
            catch (KeyNotFoundException ex)
            {
                throw new EaException(String.Format("不支持处理文件后缀为“{0}”的数据文件。", extension), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        public static ImportPlanSourceHandlerFactory GetInstance(Kernel kernel)
        {
            return kernel.ObjectPool.GetSingleton<ImportPlanSourceHandlerFactory>(() => new ImportPlanSourceHandlerFactory(kernel));
        }
    }
}

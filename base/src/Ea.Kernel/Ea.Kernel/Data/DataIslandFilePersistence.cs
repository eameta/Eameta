using System;
using System.IO;
using System.Reflection;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class DataIslandFilePersistence : IDataIslandPersistence
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 尝试获取
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <param name="dataIsland"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, Comb id, out IDataIsland dataIsland)
        {
            string filePath = runningContext.Kernel.TempDir.GetFilePath(id);
            IDataIsland islandSaveInFile = null;
            FileUtil.Mutex(filePath, delegate
                                                 {
                                                     if (File.Exists(filePath))
                                                     {
                                                         using (FileStream stream = File.OpenRead(filePath))
                                                         {
                                                             islandSaveInFile = (IDataIsland)Util.Deserialize(typeof(DataIsland), stream);
                                                         }
                                                     }
                                                 });

            if(islandSaveInFile != null)
            {
                dataIsland = islandSaveInFile;
                return true;
            }

            dataIsland = null;
            return false;
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="dataIsland"></param>
        public void Save(IRunningContext runningContext, IDataIsland dataIsland)
        {
            Logger.Start($"Save {nameof(IDataIsland)} {dataIsland.Id}.", "Save DataIsland");
            try
            {
                IDataIsland actualDataIsland = dataIsland;
                while(actualDataIsland is IDataIslandTransaction)
                {
                    actualDataIsland = ((IDataIslandTransaction)actualDataIsland).Parent;
                }
                if (dataIsland != actualDataIsland)
                {
                    ((IDataIslandTransaction)dataIsland).MergeToRoot();
                }

                byte[] bytes;
                Logger.Start($"Binary Serialize {nameof(IDataIsland)} {actualDataIsland.Id}.", "Save DataIsland");
                try
                {
                    bytes = Util.Serialize(actualDataIsland);
                }
                finally
                {
                    Logger.Stop();
                }

                Logger.Start($"Write to file {nameof(IDataIsland)} {actualDataIsland.Id} {Formatter.MemorySize(bytes.Length)}.", "Save DataIsland");
                try
                {
                    Kernel kernel = runningContext.Kernel;
                    string filePath = kernel.TempDir.GetFilePath(actualDataIsland.Id);
                    // 存储磁盘很慢7-8ms，大约是序列化耗时的16倍以上
                    FileUtil.MutexOpen(filePath,
                                       FileMode.OpenOrCreate,
                                       FileAccess.Write,
                                       FileShare.None,
                                       delegate (FileStream fs) { fs.Write(bytes, 0, bytes.Length); });
                }
                finally
                {
                    Logger.Stop();
                }
            }
            finally
            {
                Logger.Stop();
            }
        }
    }
}
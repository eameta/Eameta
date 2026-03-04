using System;
using System.IO;
using System.Threading.Tasks;
using Ea.Properties;

namespace Ea.Deployment
{
    /// <summary>
    /// 部署包基类
    /// </summary>
    public abstract class DeploymentPackage
    {
        /// <summary>
        /// 
        /// </summary>
        public static readonly string Password = "eameta";

        /// <summary>
        /// 
        /// </summary>
        public const string FILE_NAME = "EaPackage";

        /// <summary>
        /// 部署包基类
        /// </summary>
        /// <param name="baseDirectory">根路径</param>
        protected DeploymentPackage(string baseDirectory)
        {
            BaseDirectory = baseDirectory;
        }

        /// <summary>
        /// 根路径
        /// </summary>
        public string BaseDirectory
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Initialize(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            InitializeImpl(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void InitializeImpl(IRunningContext runningContext)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Save(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            SaveImpl(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void SaveImpl(IRunningContext runningContext)
        {
        }

        #region 压缩

        /// <summary>
        /// 压缩写入到流中
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="bufferSize"></param>
        public void ZipTo(Stream stream, int bufferSize = 4 * 1024 * 1024)
        {
            ZipUtil.ZipTo(BaseDirectory, stream, bufferSize, Password);
        }

        /// <summary>
        /// 压缩写入到流中（异步）
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="bufferSize"></param>
        /// <returns></returns>
        public async Task ZipToAsync(Stream stream, int bufferSize = 4 * 1024 * 1024)
        {
            await ZipUtil.ZipToAsync(BaseDirectory, stream, bufferSize, Password);
        }

        #endregion

        #region 解压缩

        /// <summary>
        /// 根据压缩文件流解压
        /// </summary>
        /// <param name="zipFileStream"></param>
        /// <param name="bufferSize"></param>
        /// <returns></returns>
        public void UnzipFrom(Stream zipFileStream, int bufferSize = 4 * 1024 * 1024)
        {
            try
            {
                ZipUtil.UnzipTo(zipFileStream, BaseDirectory, bufferSize, Password);
            }
            catch(Exception ex)
            {
                throw new DeploymentException(Resources.Ex_Ea_Deployment_DeploymentPackage_UnzipFail, ex);
            }
        }

        #endregion
    }
}
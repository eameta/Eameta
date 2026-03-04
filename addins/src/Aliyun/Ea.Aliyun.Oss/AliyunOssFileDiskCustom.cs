using Aliyun.OSS;
using Ea.FileStoring;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Aliyun.Oss
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("f87e7703-c36f-43ee-ab90-8ac4f36ba258")] //03777ef86fc3ee43ab908ac4f36ba258
    public sealed class AliyunOssFileDiskCustom: FileDiskCustom
    {
        /// <summary>
        /// 
        /// </summary>
        public string AccessKeyId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string AccessKeySecret
        {
            get;
            set;
        }

        /// <summary>
        /// Bucket
        /// </summary>
        public string BucketName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Endpoint
        {
            get;
            set;
        }

        /// <summary>
        /// Bucket域名
        /// </summary>
        public string Domain
        {
            get;
            set;
        }

        /// <summary>
        /// Bucket绑定域名
        /// </summary>
        public string BindingDomain
        {
            get;
            set;
        }

        /// <summary>
        /// 是否公共读
        /// </summary>
        public bool IsPublicRead
        {
            get;
            set;
        }

        /// <summary>
        /// 读取授权签名有效分钟数（不允许公共读时）
        /// </summary>
        public int ReadSignExpiry
        {
            get;
            set;
        } = 480;

        /// <summary>
        /// 根目录（默认为空，表示没有根目录）
        /// </summary>
        public string RootDirectoryName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IFileStorage GetStorageImpl(IRunningContext runningContext)
        {
            IFileStorage storage = new AliyunOssFileStorage(runningContext.Service<IFileDiskService>().Get(Key), this);
            storage.Initialize(runningContext);
            return storage;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public OssClient CreateClient()
        {
            return new OssClient(Endpoint, AccessKeyId, AccessKeySecret);
        }
    }
}

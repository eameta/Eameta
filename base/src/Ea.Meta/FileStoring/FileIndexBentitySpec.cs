// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Field;
using Ea.Data.Primitive;
using Ea.Globalization;
using Ea.Properties;
using Ea.Xml;

namespace Ea.FileStoring
{
    /// <summary>
    /// 文件索引规格描述
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("1a586d03-2bb8-4317-8e70-e926463623ff")] //036d581ab82b17438e70e926463623ff
    public sealed class FileIndexBentitySpec : BentitySpec
    {
        /// <summary>
        /// 文件区字段
        /// </summary>
        public string DiskBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 文件区字段
        /// </summary>
        public Int32Bfield DiskBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 文件Hash值字段
        /// </summary>
        public string HashBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 文件Hash值字段
        /// </summary>
        [TextBfieldDescription(100)]
        public TextBfield HashBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 文件大小字段
        /// </summary>
        public string SizeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 文件大小字段
        /// </summary>
        public Int64Bfield SizeBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 文件名字段（不包括扩展名）
        /// </summary>
        public string NameBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 文件名字段（不包括扩展名）
        /// </summary>
        [TextBfieldDescription(100)]
        public TextBfield NameBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 文件扩展名字段（扩展名包括句点）
        /// </summary>
        public string ExtensionBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 文件扩展名字段（扩展名包括句点）
        /// </summary>
        [TextBfieldDescription(30)]
        public TextBfield ExtensionBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 引用数字段
        /// </summary>
        public string RefCountBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 引用数字段
        /// </summary>
        [Int32BfieldDescription()]
        public Int32Bfield RefCountBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 是否存在字段
        /// </summary>
        public string IsExistsBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 是否存在字段
        /// </summary>
        [EnumBfieldDescription(typeof(NullableBoolean))]
        public EnumBfield IsExistsBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 本地文件是否存在字段
        /// </summary>
        public string IsExistsLocalBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 本地文件是否存在字段
        /// </summary>
        [EnumBfieldDescription(typeof(NullableBoolean), InitialValue = $"\"{nameof(NullableBoolean.Null)}\"")]
        public EnumBfield IsExistsLocalBfield
        {
            get;
            private set;
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (!IsValid())
            {
                return;
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ICollection<string> GetAccepts(IRunningContext runningContext)
        {
            return new HashSet<string>(ApplicationCustom.Get(runningContext).GetFileTypes());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public IFileStorage GetFileStorage(IRunningContext runningContext, Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(data), data);
            int diskKey = data.GetInt32(DiskBfield.EntityFieldName);
            FileDisk disk = runningContext.Service<IFileDiskService>().Get(diskKey);
            return disk.GetCustom(runningContext).GetStorage(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static IEnumerable<Type> GetStorageTypes(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return GetStorageManager(kernel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        private static StorageManager GetStorageManager(Kernel kernel)
        {
            return kernel.ObjectPool.GetSingleton<StorageManager>(delegate { return new StorageManager(kernel); });
        }

        #region 私有类

        /// <summary>
        /// 
        /// </summary>
        private sealed class StorageManager: IEnumerable<Type>
        {
            private readonly Dictionary<Comb, Type> idTypes = new Dictionary<Comb,Type>();

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            public StorageManager(Kernel kernel)
            {
                foreach(Type type in kernel.Extension.SimpleClass(typeof(IFileStorage)).Types)
                {
                    idTypes.Add(kernel.GetTypeId(type), type);
                }
            }

            /// <summary>
            /// 
            /// </summary>
            public Comb FirstId
            {
                get { return CUtil.First<Comb>(idTypes.Keys); }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="id"></param>
            /// <returns></returns>
            public Type Get(Comb id)
            {
                return idTypes[id];
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            IEnumerator<Type> IEnumerable<Type>.GetEnumerator()
            {
                return idTypes.Values.GetEnumerator();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            IEnumerator IEnumerable.GetEnumerator()
            {
                return idTypes.Values.GetEnumerator();
            }
        }

        #endregion
    }
}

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

namespace Ea.Data
{
    /// <summary>
    /// IFileBfield 的按类型上限扩展方法。
    /// 平台内置实现走 AbstractFileBfield/AbstractFileListBfield 的按类型重载；外部实现回退旧的无文件名方法。
    /// </summary>
    public static class IFileBfieldExtensions
    {
        /// <summary>
        /// 获取指定类型文件的上限（图片/视频走各自开关）
        /// </summary>
        /// <param name="bfield"></param>
        /// <param name="runningContext"></param>
        /// <param name="kind"></param>
        /// <returns></returns>
        public static long GetSupportFileMaxSize(this IFileBfield bfield, IRunningContext runningContext, FileKind kind)
        {
            if (bfield is AbstractFileBfield fileBfield)
            {
                return fileBfield.GetSupportFileMaxSize(runningContext, kind);
            }
            if (bfield is AbstractFileListBfield fileListBfield)
            {
                return fileListBfield.GetSupportFileMaxSize(runningContext, kind);
            }
            return bfield.GetSupportFileMaxSize(runningContext);
        }

        /// <summary>
        /// 获取指定文件的上限（按扩展名选择图片/视频/其他开关）
        /// </summary>
        /// <param name="bfield"></param>
        /// <param name="runningContext"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static long GetSupportFileMaxSize(this IFileBfield bfield, IRunningContext runningContext, string fileName)
        {
            if (bfield is AbstractFileBfield fileBfield)
            {
                return fileBfield.GetSupportFileMaxSize(runningContext, fileName);
            }
            if (bfield is AbstractFileListBfield fileListBfield)
            {
                return fileListBfield.GetSupportFileMaxSize(runningContext, fileName);
            }
            return bfield.GetSupportFileMaxSize(runningContext);
        }

        /// <summary>
        /// 按文件扩展名选择图片/视频/其他开关后校验大小
        /// </summary>
        /// <param name="bfield"></param>
        /// <param name="runningContext"></param>
        /// <param name="fileName"></param>
        /// <param name="fileSize"></param>
        /// <returns></returns>
        public static bool CheckFileSize(this IFileBfield bfield, IRunningContext runningContext, string fileName, long fileSize)
        {
            return fileSize <= bfield.GetSupportFileMaxSize(runningContext, fileName);
        }
    }
}

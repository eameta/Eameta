using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.GZip;
using ICSharpCode.SharpZipLib.Tar;
using ICSharpCode.SharpZipLib.Zip;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public static class ZipUtil
    {
        #region 压缩

        /// <summary>
        /// 压缩写入到流中
        /// </summary>
        /// <param name="sourceDirectory"></param>
        /// <param name="targetStream"></param>
        /// <param name="bufferSize"></param>
        /// <param name="password"></param>
        public static void ZipTo(string sourceDirectory, Stream targetStream, int bufferSize = 4 * 1024 * 1024, string password = null)
        {
            // 确保缓冲区大小在4096至2<<27（256M）之间
            bufferSize = Math.Min(Math.Max(bufferSize, 4096), 2 << 27);
            using (ZipOutputStream zipStream = new ZipOutputStream(targetStream))
            {
                zipStream.SetLevel(6);
                if (password != null)
                {
                    zipStream.Password = password;
                }

                byte[] buffer = new byte[bufferSize];

                foreach (string fileName in Directory.GetFiles(sourceDirectory))
                {
                    WriteToZipOutputStream(zipStream, fileName, buffer);
                }

                // 结束并关闭流（重要）
                zipStream.Finish();
                zipStream.Close();
            }
        }

        /// <summary>
        /// 压缩写入到流中
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="targetStream"></param>
        /// <param name="bufferSize"></param>
        /// <param name="password"></param>
        public static void ZipFile(string filePath, Stream targetStream, int bufferSize = 4 * 1024 * 1024, string password = null)
        {
            // 确保缓冲区大小在4096至2<<27（256M）之间
            bufferSize = Math.Min(Math.Max(bufferSize, 4096), 2 << 27);
            using (ZipOutputStream zipStream = new ZipOutputStream(targetStream))
            {
                zipStream.SetLevel(6);
                if (password != null)
                {
                    zipStream.Password = password;
                }

                byte[] buffer = new byte[bufferSize];

                WriteToZipOutputStream(zipStream, filePath, buffer);

                // 结束并关闭流（重要）
                zipStream.Finish();
                zipStream.Close();
            }
        }

        /// <summary>
        /// 写入文件内容到压缩输出流
        /// </summary>
        /// <param name="zipStream"></param>
        /// <param name="filePath"></param>
        /// <param name="buffer"></param>
        private static void WriteToZipOutputStream(ZipOutputStream zipStream, string filePath, byte[] buffer)
        {
            FileInfo fileInfo = new FileInfo(filePath);
            ZipEntry entry = new ZipEntry(fileInfo.Name);
            entry.DateTime = fileInfo.LastWriteTime;
            zipStream.PutNextEntry(entry);

            int bufferSize = buffer.Length;
            using (FileStream fileStream = File.OpenRead(filePath))
            {
                int readed;
                do
                {
                    readed = fileStream.Read(buffer, 0, bufferSize);
                    zipStream.Write(buffer, 0, readed);
                } while (readed > 0);
            }
        }

        #endregion

        #region 解压缩

        /// <summary>
        /// 根据压缩文件流解压
        /// </summary>
        /// <param name="sourceZipFilePath"></param>
        /// <param name="targetDirectory"></param>
        /// <param name="bufferSize"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public static void UntargzTo(string sourceZipFilePath, string targetDirectory, int bufferSize = 4 * 1024 * 1024)
        {
            ArgumentValidation.CheckEmpty(nameof(sourceZipFilePath), sourceZipFilePath);
            using (FileStream fsIn = File.OpenRead(sourceZipFilePath))
            using (GZipInputStream gzipIn = new GZipInputStream(fsIn, bufferSize))
            using (TarArchive tarArchive = TarArchive.CreateInputTarArchive(gzipIn, Encoding.UTF8))
            {
                tarArchive.ExtractContents(targetDirectory);
            }
        }

        /// <summary>
        /// 根据压缩文件流解压
        /// </summary>
        /// <param name="sourceZipFilePath"></param>
        /// <param name="targetDirectory"></param>
        /// <param name="bufferSize"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public static void UnzipTo(string sourceZipFilePath, string targetDirectory, int bufferSize = 4 * 1024 * 1024, string password = null)
        {
            ArgumentValidation.CheckEmpty(nameof(sourceZipFilePath), sourceZipFilePath);
            using (FileStream sourceZipFileStream = new FileStream(sourceZipFilePath, FileMode.Open, FileAccess.Read))
            {
                UnzipTo(sourceZipFileStream, targetDirectory, bufferSize, password);
            }
        }

        /// <summary>
        /// 根据压缩文件流解压
        /// </summary>
        /// <param name="sourceZipFileStream"></param>
        /// <param name="targetDirectory"></param>
        /// <param name="bufferSize"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public static void UnzipTo(Stream sourceZipFileStream, string targetDirectory, int bufferSize = 4 * 1024 * 1024, string password = null)
        {
            // 确保缓冲区大小在4096至2<<27（256M）之间
            bufferSize = Math.Min(Math.Max(bufferSize, 4096), 2 << 27);
            using (ZipFile zf = new ZipFile(sourceZipFileStream))
            {
                if (password != null)
                {
                    zf.Password = password;
                }
                byte[] buffer = new byte[bufferSize];
                foreach (ZipEntry entry in zf)
                {
                    UnzipTo(zf.GetInputStream(entry), entry, targetDirectory, buffer);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="inputStream"></param>
        /// <param name="zipEntry"></param>
        /// <param name="directoryPath"></param>
        /// <param name="buffer"></param>
        private static void UnzipTo(Stream inputStream, ZipEntry zipEntry, string directoryPath, byte[] buffer)
        {
            string fullPath = Path.Combine(directoryPath, zipEntry.Name);
            if (zipEntry.IsDirectory)
            {
                Util.EnsureDirectory(fullPath);
                return;
            }

            using (FileStream outputStream = File.Create(fullPath))
            {
                StreamUtils.Copy(inputStream, outputStream, buffer);
            }
        }

        #endregion
    }
}

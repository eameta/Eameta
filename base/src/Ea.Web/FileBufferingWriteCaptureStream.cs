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

using Microsoft.AspNetCore.WebUtilities;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Ea.Web;

/// <summary>
/// 捕获流开头的部分内容
/// </summary>
public sealed class FileBufferingWriteCaptureStream : Stream
{
    private readonly FileBufferingWriteStream _innerStream;
    private readonly MemoryStream _captureBuffer;
    private readonly int _maxCaptureBytes;
    private long _bytesWritten = 0;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="innerStream"></param>
    /// <param name="maxCaptureBytes"></param>
    public FileBufferingWriteCaptureStream(FileBufferingWriteStream innerStream, int maxCaptureBytes = 1024)
    {
        _innerStream = innerStream;
        _maxCaptureBytes = maxCaptureBytes;
        _captureBuffer = new MemoryStream(1024);
    }

    /// <summary>
    /// 提供已捕获的部分内容（UTF-8 解码）
    /// </summary>
    /// <returns></returns>
    public string GetCapturedText()
    {
        var buffer = _captureBuffer.ToArray();
        return System.Text.Encoding.UTF8.GetString(buffer);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="buffer"></param>
    /// <param name="offset"></param>
    /// <param name="count"></param>
    public override void Write(byte[] buffer, int offset, int count)
    {
        Capture(buffer, offset, count);
        _innerStream.Write(buffer, offset, count);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="buffer"></param>
    /// <param name="offset"></param>
    /// <param name="count"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public override async Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken = default)
    {
        Capture(buffer, offset, count);
        await _innerStream.WriteAsync(buffer, offset, count, cancellationToken);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="buffer"></param>
    /// <param name="offset"></param>
    /// <param name="count"></param>
    private void Capture(byte[] buffer, int offset, int count)
    {
        if (_bytesWritten < _maxCaptureBytes)
        {
            var remaining = _maxCaptureBytes - (int)_bytesWritten;
            var toCapture = Math.Min(count, remaining);
            if (toCapture > 0)
            {
                _captureBuffer.Write(buffer, offset, toCapture);
                _bytesWritten += toCapture;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="target"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task DrainBufferAsync(Stream target, CancellationToken cancellationToken = default)
    {
        await _innerStream.DrainBufferAsync(target, cancellationToken: default);
    }

    // --- 其他 Stream 成员透传 ---
    public override bool CanRead => _innerStream.CanRead;
    public override bool CanSeek => _innerStream.CanSeek;
    public override bool CanWrite => _innerStream.CanWrite;
    public override long Length => _innerStream.Length;
    public override long Position { get => _innerStream.Position; set => _innerStream.Position = value; }

    public override void Flush() => _innerStream.Flush();
    public override Task FlushAsync(CancellationToken cancellationToken) => _innerStream.FlushAsync(cancellationToken);

    public override int Read(byte[] buffer, int offset, int count) => _innerStream.Read(buffer, offset, count);
    public override long Seek(long offset, SeekOrigin origin) => _innerStream.Seek(offset, origin);
    public override void SetLength(long value) => _innerStream.SetLength(value);
}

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
using System.Buffers;
using System.IO;
using System.Text;
using System.Text.Json;

namespace Ea.Json;

/// <summary>
/// 支持从 Stream 流式读取的 Utf8JsonReader 封装器。
/// 自动处理分块、跨缓冲区 token 和前导注释。
/// </summary>
public ref struct StreamUtf8JsonReader
{
    private readonly Stream _stream;
    private byte[] _buffer;
    private byte[] _leftover;
    private readonly int _bufferSize;
    private bool _isFinalBlock;
    private bool _disposed;

    // 当前有效的 reader（可能未初始化）
    private Utf8JsonReader _reader;
    private readonly JsonReaderState _initialState;
    private bool _readerInitialized;

    /// <summary>
    /// 初始化流式 JSON reader。
    /// </summary>
    public StreamUtf8JsonReader(Stream stream, JsonReaderOptions options, int bufferSize = 16 * 1024)
    {
        if (stream == null) throw new ArgumentNullException(nameof(stream));
        if (!stream.CanRead) throw new ArgumentException("Stream is not readable.", nameof(stream));

        _stream = stream;
        _bufferSize = bufferSize;
        _buffer = new byte[bufferSize];
        _leftover = Array.Empty<byte>();
        _isFinalBlock = false;
        _disposed = false;
        _reader = default;
        _initialState = new JsonReaderState(options);
        _readerInitialized = false;
    }



    /// <summary>
    /// 读取下一个 JSON token。
    /// 自动处理跨缓冲区情况。
    /// </summary>
    public bool Read()
    {
        if (_disposed) ThrowObjectDisposed();

        while (true)
        {
            // 如果 reader 有效且能读取，直接返回
            if (_readerInitialized)
            {
                try
                {
                    if (_reader.Read())
                        return true;
                    else
                    {
                        _ = _reader;
                    }
                }
                catch (System.Text.Json.JsonException)
                {
                    // 如果是非最终块，可能是数据不完整，继续读
                    if (!_isFinalBlock)
                    {
                        // fall through to read next chunk
                    }
                    else
                    {
                        throw; // 最终块还出错，抛出
                    }
                }

                // 当前 reader 已耗尽，检查是否为最终块
                if (_isFinalBlock)
                    return false; // 真正结束

                // 否则：保留未消费字节作为 leftover
                long consumed = _reader.BytesConsumed;
                if (consumed < _leftover.Length) // _leftover 是上一次的完整输入
                {
                    byte[] oldLeftover = _leftover;
                    _leftover = new byte[oldLeftover.Length - (int)consumed];
                    Array.Copy(oldLeftover, (int)consumed, _leftover, 0, _leftover.Length);
                }
                else
                {
                    _leftover = Array.Empty<byte>();
                }
            }

            // 需要读取新数据
            int bytesRead = _stream.Read(_buffer, 0, _bufferSize);
            _isFinalBlock = bytesRead == 0;

            // 构造新的输入：leftover + 新读取的数据
            byte[] currentInput;
            if (_leftover.Length == 0)
            {
                if (_isFinalBlock)
                    return false; // 真正结束
                currentInput = new byte[bytesRead];
                Array.Copy(_buffer, 0, currentInput, 0, bytesRead);
            }
            else
            {
                currentInput = new byte[_leftover.Length + bytesRead];
                Array.Copy(_leftover, 0, currentInput, 0, _leftover.Length);
                if (bytesRead > 0)
                    Array.Copy(_buffer, 0, currentInput, _leftover.Length, bytesRead);
                _leftover = Array.Empty<byte>(); // 清空，因为已合并
            }

            // 创建新 reader
            var sequence = new ReadOnlySequence<byte>(currentInput);
            if (!_readerInitialized)
            {
                _reader = new Utf8JsonReader(sequence, isFinalBlock: _isFinalBlock, state: _initialState);
                _readerInitialized = true;
            }
            else
            {
                _reader = new Utf8JsonReader(sequence, isFinalBlock: _isFinalBlock, state: _reader.CurrentState);
            }

            // 保存 currentInput 为新的 _leftover（用于下次计算 BytesConsumed）
            _leftover = currentInput;
        }
    }

    /// <summary>
    /// 获取当前 token 类型。
    /// </summary>
    public JsonTokenType TokenType => _reader.TokenType;

    /// <summary>
    /// 获取当前字符串值（仅当 TokenType 为 String）。
    /// </summary>
    public ReadOnlySpan<byte> GetValueSpan() => _reader.ValueSpan;

    /// <summary>
    /// 获取当前字符串值（解码为 string）。
    /// </summary>
    public string GetString() => _reader.GetString();

    /// <summary>
    /// 获取当前数值（如 Number）。
    /// </summary>
    public double GetDouble() => _reader.GetDouble();

    /// <summary>
    /// 获取当前布尔值。
    /// </summary>
    public bool GetBoolean() => _reader.GetBoolean();

    /// <summary>
    /// 获取注释内容（仅当 TokenType 为 Comment）。
    /// </summary>
    public string GetComment() => _reader.GetComment();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public bool TryGetInt32(out int value)
    {
        return _reader.TryGetInt32(out value);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public bool TryGetInt64(out long value)
    {
        return _reader.TryGetInt64(out value);
    }

    ///
    public ReadOnlySpan<byte> ValueSpan => _reader.ValueSpan;

    /// <summary>
    /// 释放内部缓冲区。
    /// </summary>
    public void Dispose()
    {
        if (!_disposed)
        {
            if (_buffer != null)
            {
                _buffer = null;
            }
            _leftover = null;
            _disposed = true;
        }
    }

    private static void ThrowObjectDisposed() => throw new ObjectDisposedException(nameof(StreamUtf8JsonReader));
}
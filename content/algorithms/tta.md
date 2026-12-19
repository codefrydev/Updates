---
title: "TTA"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "TTA (The True Audio) is a fast, real-time lossless audio compression algorithm combining channel decorrelation, adaptive linear prediction, and Golomb-Rice coding."
tags: ["Algorithms", "Compression"]
keywords: ["TTA", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/tta.png"
    alt: "TTA algorithm thumbnail"
---

**TTA** (*The True Audio*) is a lossless audio compression format and algorithm designed for real-time encoding and decoding of multi-channel PCM audio (8-, 16-, and 24-bit) with low computational complexity and fast random seeking.

## How It Works

{{< algo-sim algo="tta" family="compression" gif="../../algorithms/gifs/tta.gif" alt="Step-by-step visualization of TTA" >}}

A TTA encoder processes independent fixed-duration frames (typically $\approx 1.0448\text{ s}$ per frame, protected by CRC-32 checksums and indexed by a frame seek table) through three lossless stages:

1. **Channel Decorrelation**:  
   For stereo audio $(L_t, R_t)$, inter-channel correlation is removed via an invertible integer transform:
   $$
   \begin{cases}
   \Delta_t = R_t - L_t \cr
   M_t = L_t + \lfloor \Delta_t / 2 \rfloor
   \end{cases}
   \qquad \Longleftrightarrow \qquad
   \begin{cases}
   L_t = M_t - \lfloor \Delta_t / 2 \rfloor \cr
   R_t = L_t + \Delta_t
   \end{cases}
   $$

2. **Adaptive Linear Prediction**:  
   Each channel is passed through a short-order adaptive FIR predictor (and fixed pre-emphasis filter) that estimates the next sample $\hat{x}_t$ from the $P$ most recent samples and updates its integer weights $\mathbf{w}$ using a sign-based LMS rule:
   $$
   \hat{x}_t = \left\lfloor \frac{1}{2^s} \sum_{i=1}^{P} w_i \, x_{t-i} \right\rfloor, \qquad e_t = x_t - \hat{x}_t
   $$
   Because $\mathbf{w}$ is updated using only already-decoded samples, the decoder reproduces the exact same $\hat{x}_t$ without transmitting filter coefficients.

3. **Adaptive Golomb–Rice Entropy Coding**:  
   Signed residuals $e_t$ are mapped to non-negative integers via ZigZag mapping:
   $$
   u_t = \begin{cases}
   2 e_t & \text{if } e_t \ge 0 \cr
   -2 e_t - 1 & \text{if } e_t < 0
   \end{cases}
   $$
   Each $u_t$ is split by a dynamically adapted Rice parameter $k$ into a quotient $q = \lfloor u_t / 2^k \rfloor$ (encoded in **unary**) and a remainder $r = u_t \bmod 2^k$ (encoded in $k$-bit binary).

## Complexity and Trade-Offs

| Metric | Property | Notes |
| --- | --- | --- |
| Time Complexity | $O(N)$ for $N$ samples | Small fixed-order FIR filter ($P \approx 8$) + bit-level Rice coding |
| Compression Ratio | $\approx 30\%\text{–}70\%$ of raw PCM | Comparable to FLAC; slightly lower than heavy asymmetric codecs like Monkey's Audio |
| Random Access | $O(1)$ frame lookup | Seek table stores byte offsets of independent frames |

## C# Implementation

Below is a complete, self-contained TTA-style lossless stereo audio codec demonstrating channel decorrelation, adaptive sign-LMS linear prediction, and adaptive Golomb–Rice bit-stream coding.

```csharp
using System;
using System.Collections.Generic;

public static class TtaCodec
{
    private const int FilterOrder = 4;
    private const int WeightShift = 10;

    public static byte[] EncodeStereo(ReadOnlySpan<short> left, ReadOnlySpan<short> right)
    {
        if (left.Length != right.Length)
            throw new ArgumentException("Channel lengths must match.");

        int n = left.Length;
        var mid = new int[n];
        var side = new int[n];

        for (int i = 0; i < n; i++)
        {
            int d = right[i] - left[i];
            int m = left[i] + (d >> 1);
            mid[i] = m;
            side[i] = d;
        }

        var writer = new BitWriter();
        writer.WriteUInt32((uint)n);
        EncodeChannel(mid, writer);
        EncodeChannel(side, writer);
        return writer.ToArray();
    }

    public static (short[] Left, short[] Right) DecodeStereo(byte[] data)
    {
        var reader = new BitReader(data);
        int n = (int)reader.ReadUInt32();
        int[] mid = DecodeChannel(n, reader);
        int[] side = DecodeChannel(n, reader);

        var left = new short[n];
        var right = new short[n];
        for (int i = 0; i < n; i++)
        {
            int l = mid[i] - (side[i] >> 1);
            int r = l + side[i];
            left[i] = (short)l;
            right[i] = (short)r;
        }

        return (left, right);
    }

    private static void EncodeChannel(int[] samples, BitWriter writer)
    {
        var weights = new int[FilterOrder];
        var history = new int[FilterOrder];
        int riceSum = 16;

        foreach (int sample in samples)
        {
            int pred = Predict(weights, history);
            int residual = sample - pred;
            UpdateFilter(weights, history, sample, residual);

            uint u = ZigZagEncode(residual);
            int k = ComputeRiceK(riceSum);
            WriteRice(writer, u, k);
            riceSum += (int)u - (riceSum >> 4);
        }
    }

    private static int[] DecodeChannel(int count, BitReader reader)
    {
        var samples = new int[count];
        var weights = new int[FilterOrder];
        var history = new int[FilterOrder];
        int riceSum = 16;

        for (int i = 0; i < count; i++)
        {
            int k = ComputeRiceK(riceSum);
            uint u = ReadRice(reader, k);
            int residual = ZigZagDecode(u);

            int pred = Predict(weights, history);
            int sample = pred + residual;
            samples[i] = sample;

            UpdateFilter(weights, history, sample, residual);
            riceSum += (int)u - (riceSum >> 4);
        }

        return samples;
    }

    private static int Predict(int[] weights, int[] history)
    {
        long sum = 0;
        for (int i = 0; i < FilterOrder; i++)
            sum += (long)weights[i] * history[i];
        return (int)(sum >> WeightShift);
    }

    private static void UpdateFilter(int[] weights, int[] history, int sample, int residual)
    {
        int sign = Math.Sign(residual);
        if (sign != 0)
        {
            for (int i = 0; i < FilterOrder; i++)
                weights[i] += sign * Math.Sign(history[i]);
        }

        for (int i = FilterOrder - 1; i > 0; i--)
            history[i] = history[i - 1];
        history[0] = sample;
    }

    private static int ComputeRiceK(int riceSum)
    {
        int k = 0;
        int avg = riceSum >> 4;
        while ((1 << k) < avg && k < 15)
            k++;
        return k;
    }

    private static uint ZigZagEncode(int v) => (uint)((v << 1) ^ (v >> 31));
    private static int ZigZagDecode(uint u) => (int)(u >> 1) ^ -(int)(u & 1);

    private static void WriteRice(BitWriter writer, uint value, int k)
    {
        uint q = value >> k;
        for (uint i = 0; i < q; i++)
            writer.WriteBit(1);
        writer.WriteBit(0);
        writer.WriteBits(value & ((1u << k) - 1), k);
    }

    private static uint ReadRice(BitReader reader, int k)
    {
        uint q = 0;
        while (reader.ReadBit() == 1)
            q++;
        uint r = reader.ReadBits(k);
        return (q << k) | r;
    }

    private sealed class BitWriter
    {
        private readonly List<byte> _bytes = new();
        private byte _current;
        private int _bitCount;

        public void WriteBit(int bit)
        {
            _current = (byte)((_current << 1) | (bit & 1));
            if (++_bitCount == 8)
            {
                _bytes.Add(_current);
                _current = 0;
                _bitCount = 0;
            }
        }

        public void WriteBits(uint value, int count)
        {
            for (int i = count - 1; i >= 0; i--)
                WriteBit((int)((value >> i) & 1));
        }

        public void WriteUInt32(uint value) => WriteBits(value, 32);

        public byte[] ToArray()
        {
            if (_bitCount > 0)
                _bytes.Add((byte)(_current << (8 - _bitCount)));
            return _bytes.ToArray();
        }
    }

    private sealed class BitReader
    {
        private readonly byte[] _bytes;
        private int _bytePos;
        private int _bitPos = 8;

        public BitReader(byte[] bytes) => _bytes = bytes;

        public int ReadBit()
        {
            if (_bitPos == 8)
            {
                if (_bytePos >= _bytes.Length)
                    throw new InvalidOperationException("Unexpected end of stream.");
                _bitPos = 0;
                _bytePos++;
            }
            int bit = (_bytes[_bytePos - 1] >> (7 - _bitPos)) & 1;
            _bitPos++;
            return bit;
        }

        public uint ReadBits(int count)
        {
            uint val = 0;
            for (int i = 0; i < count; i++)
                val = (val << 1) | (uint)ReadBit();
            return val;
        }

        public uint ReadUInt32() => ReadBits(32);
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})

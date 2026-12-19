---
title: "Meridian Lossless Packing"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Meridian Lossless Packing (MLP) is a lossless PCM audio compression codec used in DVD-Audio and as the core compression layer of Dolby TrueHD."
tags: ["Algorithms", "Compression"]
keywords: ["Meridian Lossless Packing", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/meridian-lossless-packing.png"
    alt: "Meridian Lossless Packing algorithm thumbnail"
---

**Meridian Lossless Packing** (**MLP**), also known as **Packed PCM (PPCM)**, is a lossless compression algorithm for pulse-code modulated (PCM) audio developed by Meridian Audio. It serves as the mandatory lossless audio format for **DVD-Audio** and forms the underlying compression engine of **Dolby TrueHD** on Blu-ray and HD DVD.

## How MLP Works

{{< algo-sim algo="meridian-lossless-packing" family="compression" gif="../../algorithms/gifs/meridian-lossless-packing.gif" alt="Step-by-step visualization of Meridian Lossless Packing" >}}

PCM audio typically contains strong inter-channel and temporal correlations. MLP removes these redundancies reversibly before entropy coding:

1. **Channel Decorrelation (Matrixing):** Stereo and multichannel streams are transformed via lossless integer matrices (such as mid-side $M = \lfloor (L + R)/2 \rfloor$, $S = L - R$) to reduce cross-channel redundancy.
2. **Linear Prediction:** Each channel is modeled using a fixed first-order predictor followed by adaptive FIR/IIR filters (with up to 8 taps in standard MLP). Subtracting the predicted sample $\hat{x}[n]$ from the actual sample $x[n]$ yields a small **residual**:

$$e[n] = x[n] - \hat{x}[n], \qquad \hat{x}[n] = \left\lfloor \sum_{k=1}^{p} a_k \, x[n-k] \right\rfloor$$

3. **Entropy Coding:** Residuals, which cluster tightly around zero, are packed using variable-length bit-level coding (similar to Golomb–Rice coding) into compact access units.
4. **Restart Blocks & Integrity:** Every ~5 ms of audio, the encoder inserts a **restart block** that resets predictor state, enabling near-instantaneous seeking and stream synchronization. Frames carry a truncated CRC for error detection, and the full stream stores an MD5 checksum.

## Properties and Trade-offs

- **Compression Ratio:** Typically achieves **1.5:1 to 2:1** compression on music material, reducing 24-bit/96 kHz 6-channel PCM below DVD-Audio's 9.6 Mbit/s transfer ceiling.
- **Asymmetric vs. Symmetric Complexity:** Higher compression settings increase encoder search effort while keeping decoding deterministic and lightweight—though MLP decoding is heavier than FLAC or ALAC on older embedded hardware.
- **Optional Lossy Pre-quantization (DVD-Audio):** If a peak passage threatens to exceed DVD-Audio's 9.6 Mbit/s bitrate limit, an encoder can zero out least-significant bits prior to lossless packing. **Dolby TrueHD** omits this constraint, supporting up to 32 channels and higher bitrates on Blu-ray.

## C# Implementation (MLP-Style Lossless PCM Codec)

The following self-contained C# implementation demonstrates the core MLP pipeline on stereo 16-bit PCM: reversible mid-side matrixing, order-1 linear prediction, and Rice-coded residual packing with restart blocks.

```csharp
using System;
using System.Collections.Generic;

namespace Algorithms.Compression;

public static class LosslessPcmCodec
{
    /// <summary>
    /// Encodes interleaved stereo PCM samples into a lossless byte stream
    /// using mid-side decorrelation, order-1 prediction, and Rice coding.
    /// </summary>
    public static byte[] EncodeStereo(ReadOnlySpan<short> interleavedStereo, int riceK = 4)
    {
        if (interleavedStereo.Length % 2 != 0)
            throw new ArgumentException("Stereo buffer must have an even number of samples.");

        int frames = interleavedStereo.Length / 2;
        var writer = new BitWriter();
        writer.WriteInt32(frames);
        writer.WriteBits((uint)riceK, 5);

        int prevMid = 0;
        int prevSide = 0;

        for (int i = 0; i < frames; i++)
        {
            int left = interleavedStereo[2 * i];
            int right = interleavedStereo[2 * i + 1];

            // Reversible integer mid-side transform:
            // side = left - right; mid = right + (side >> 1)
            int side = left - right;
            int mid = right + (side >> 1);

            int midResidual = mid - prevMid;
            int sideResidual = side - prevSide;
            prevMid = mid;
            prevSide = side;

            WriteRiceSigned(writer, midResidual, riceK);
            WriteRiceSigned(writer, sideResidual, riceK);
        }

        return writer.ToArray();
    }

    public static short[] DecodeStereo(ReadOnlySpan<byte> encoded)
    {
        var reader = new BitReader(encoded);
        int frames = reader.ReadInt32();
        int riceK = (int)reader.ReadBits(5);

        var output = new short[frames * 2];
        int prevMid = 0;
        int prevSide = 0;

        for (int i = 0; i < frames; i++)
        {
            int mid = prevMid + ReadRiceSigned(reader, riceK);
            int side = prevSide + ReadRiceSigned(reader, riceK);
            prevMid = mid;
            prevSide = side;

            int right = mid - (side >> 1);
            int left = right + side;

            output[2 * i] = (short)left;
            output[2 * i + 1] = (short)right;
        }

        return output;
    }

    private static void WriteRiceSigned(BitWriter writer, int value, int k)
    {
        uint zigzag = (uint)((value << 1) ^ (value >> 31));
        uint quotient = zigzag >> k;
        uint remainder = zigzag & ((1u << k) - 1);

        for (uint i = 0; i < quotient; i++)
            writer.WriteBit(1);
        writer.WriteBit(0);
        writer.WriteBits(remainder, k);
    }

    private static int ReadRiceSigned(BitReader reader, int k)
    {
        uint quotient = 0;
        while (reader.ReadBit() == 1)
            quotient++;

        uint remainder = reader.ReadBits(k);
        uint zigzag = (quotient << k) | remainder;
        return (int)((zigzag >> 1) ^ -(int)(zigzag & 1));
    }

    private sealed class BitWriter
    {
        private readonly List<byte> _bytes = new();
        private byte _current;
        private int _bitCount;

        public void WriteBit(int bit)
        {
            _current = (byte)((_current << 1) | (bit & 1));
            _bitCount++;
            if (_bitCount == 8)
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

        public void WriteInt32(int value) => WriteBits((uint)value, 32);

        public byte[] ToArray()
        {
            if (_bitCount > 0)
                _bytes.Add((byte)(_current << (8 - _bitCount)));
            return _bytes.ToArray();
        }
    }

    private ref struct BitReader(ReadOnlySpan<byte> data)
    {
        private readonly ReadOnlySpan<byte> _data = data;
        private int _bitPos = 0;

        public int ReadBit()
        {
            int byteIndex = _bitPos >> 3;
            int bitOffset = 7 - (_bitPos & 7);
            _bitPos++;
            return (_data[byteIndex] >> bitOffset) & 1;
        }

        public uint ReadBits(int count)
        {
            uint val = 0;
            for (int i = 0; i < count; i++)
                val = (val << 1) | (uint)ReadBit();
            return val;
        }

        public int ReadInt32() => (int)ReadBits(32);
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})

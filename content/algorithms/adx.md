---
title: "ADX"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "CRI Middleware's ADX lossy ADPCM audio format for video games: frame structure, loop points, and C# header parser."
tags: ["Algorithms", "Compression", "Audio"]
keywords: ["ADX", "ADPCM", "CRI Middleware", "Audio codec", "C#"]
cover:
    image: "algorithms/covers/adx.png"
    alt: "ADX algorithm thumbnail"
---

**ADX** is a lossy proprietary **ADPCM** (Adaptive Differential Pulse-Code Modulation) audio storage and compression format developed by **CRI Middleware** and widely used in video games (Dreamcast, PlayStation 2, GameCube, Wii, and modern titles) for low-CPU streaming background music with seamless hardware-friendly looping.

## Key Characteristics

{{< algo-sim algo="adx" family="compression" gif="../../algorithms/gifs/adx.gif" alt="Step-by-step visualization of ADX" >}}

- **Fixed-size 18-byte frames**: Each frame encodes **32** 16-bit PCM samples as 32 4-bit nibbles (16 bytes) plus a 2-byte scale factor (`~4.5:1` compression ratio).
- **Predictor filter**: Uses a 2-tap second-order linear prediction filter derived from the cutoff frequency stored in the header.
- **Sample-accurate looping**: The header stores loop start/end sample offsets and byte offsets, allowing seamless music loops without decoding glitches.
- **Low decoding overhead**: Only integer shifts and multiplies per sample, ideal for consoles and mobile devices.

## C# Header Parser & Frame Decoder

```csharp
using System;
using System.Buffers.Binary;

public static class AdxDecoder
{
    public sealed record AdxHeader(
        int DataOffset,
        byte BlockSize,
        byte BitsPerSample,
        int Channels,
        int SampleRate,
        int TotalSamples);

    public static AdxHeader ParseHeader(ReadOnlySpan<byte> data)
    {
        if (data.Length < 20 || BinaryPrimitives.ReadUInt16BigEndian(data) != 0x8000)
            throw new FormatException("Invalid ADX magic bytes (expected 0x8000).");

        int copyrightOffset = BinaryPrimitives.ReadUInt16BigEndian(data.Slice(2, 2));
        byte encodingType = data[4];
        byte blockSize = data[5];
        byte bitsPerSample = data[6];
        byte channels = data[7];
        int sampleRate = BinaryPrimitives.ReadInt32BigEndian(data.Slice(8, 4));
        int totalSamples = BinaryPrimitives.ReadInt32BigEndian(data.Slice(12, 4));

        if (encodingType != 3 && encodingType != 4)
            throw new NotSupportedException($"Unsupported ADX encoding type {encodingType}.");

        return new AdxHeader(
            DataOffset: copyrightOffset + 4,
            BlockSize: blockSize,
            BitsPerSample: bitsPerSample,
            Channels: channels,
            SampleRate: sampleRate,
            TotalSamples: totalSamples);
    }

    /// <summary>Decodes one 18-byte ADX frame (32 samples) using 2-tap ADPCM prediction.</summary>
    public static void DecodeFrame(
        ReadOnlySpan<byte> frame,
        Span<short> output32,
        ref int hist1,
        ref int hist2,
        int coeff1,
        int coeff2)
    {
        int scale = BinaryPrimitives.ReadInt16BigEndian(frame.Slice(0, 2)) + 1;

        for (int i = 0; i < 32; i++)
        {
            byte b = frame[2 + (i >> 1)];
            int nibble = (i & 1) == 0 ? (b >> 4) : (b & 0x0F);
            if (nibble >= 8) nibble -= 16; // sign-extend 4-bit nibble

            int predicted = (coeff1 * hist1 + coeff2 * hist2) >> 12;
            int sample = Math.Clamp(predicted + nibble * scale, short.MinValue, short.MaxValue);

            hist2 = hist1;
            hist1 = sample;
            output32[i] = (short)sample;
        }
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})

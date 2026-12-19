---
title: "Microsoft Point-to-Point Compression"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Microsoft Point-to-Point Compression (MPPC, RFC 2118) is an LZ77-based streaming compression protocol operating at OSI Layer 2 over PPP links."
tags: ["Algorithms", "Compression"]
keywords: ["Microsoft Point-to-Point Compression", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/microsoft-point-to-point-compression.png"
    alt: "Microsoft Point-to-Point Compression algorithm thumbnail"
---

**Microsoft Point-to-Point Compression** (**MPPC**), specified in **RFC 2118**, is a stateful, streaming data compression algorithm based on **LZ77** with an 8,192-byte ($8\text{ KiB}$) sliding history window. Designed for Point-to-Point Protocol (PPP) links at OSI Layer 2, MPPC compresses packets in software on the host CPU before transmission over serial or dial-up modems.

## How MPPC Works

{{< algo-sim algo="microsoft-point-to-point-compression" family="compression" gif="../../algorithms/gifs/microsoft-point-to-point-compression.gif" alt="Step-by-step visualization of Microsoft Point-to-Point Compression" >}}

MPPC maintains a circular **8,192-byte history buffer** shared between sender and receiver across consecutive packets:

1. **Literal vs. Match Encoding:** As incoming bytes are scanned, the encoder searches the history buffer for the longest matching substring of length $L \ge 3$ at backward offset $d \in [1, 8191]$.
   - **Literals:** Unmatched bytes are emitted directly—in RFC 2118, ASCII bytes ($< 128$) use a `0` prefix followed by 7 bits, while high-bit bytes ($\ge 128$) use a `10` prefix followed by 7 bits.
   - **Copy Tuples:** Matched substrings are emitted as variable-length bit-packed `(offset, length)` pairs, using compact prefixes for short offsets ($< 64$, $< 320$) and short lengths.
2. **Packet Framing Flags:** Each MPPC frame header carries control bits:
   - **Flushed (`A`):** Resets the history dictionary to recover from packet loss.
   - **Restart (`B`):** Moves the history write pointer back to the start of the buffer when a packet would overflow the 8 KiB window.
   - **Compressed (`C`):** Indicates whether the payload is compressed or sent raw if expansion occurred.

## Properties and Trade-offs

- **Host CPU vs. Modem Hardware:** Unlike hardware modem compression (V.42bis / V.44) at OSI Layer 1—which is constrained by serial port baud rates (typically $115.2\text{ kbit/s}$) and tiny modem RAM—MPPC runs in the OS network stack with large buffers and CPU resources, achieving up to **8:1** compression on redundant traffic.
- **Stateful Sensitivity:** Because the 8 KiB dictionary persists across packets, a lost or out-of-order frame desynchronizes the decoder until a packet with the **Flushed** bit resets state.
- **Complexity:** Encoding is $O(n)$ average time per packet using a hash-chained match finder over the 8 KiB window; decoding is $O(n)$ with minimal memory ($8\text{ KiB}$).

## C# Implementation (MPPC-Style 8 KiB Sliding Window Codec)

The following C# implementation demonstrates an MPPC-style stateful LZ77 sliding-window compressor and decompressor using an 8,192-byte history buffer and variable-length match encoding.

```csharp
using System;
using System.Collections.Generic;

namespace Algorithms.Compression;

public sealed class MppcSlidingWindowCodec
{
    public const int WindowSize = 8192;
    private const int MinMatchLength = 3;
    private const int MaxMatchLength = 255 + MinMatchLength;

    public byte[] Compress(ReadOnlySpan<byte> input)
    {
        var output = new List<byte>(input.Length);
        int pos = 0;

        while (pos < input.Length)
        {
            int bestLen = 0;
            int bestOffset = 0;
            int searchStart = Math.Max(0, pos - (WindowSize - 1));

            for (int candidate = pos - 1; candidate >= searchStart; candidate--)
            {
                int len = 0;
                int maxLen = Math.Min(MaxMatchLength, input.Length - pos);
                while (len < maxLen && input[candidate + len] == input[pos + len])
                    len++;

                if (len >= MinMatchLength && len > bestLen)
                {
                    bestLen = len;
                    bestOffset = pos - candidate;
                    if (bestLen == maxLen)
                        break;
                }
            }

            if (bestLen >= MinMatchLength)
            {
                // Token 1: 13-bit offset + 8-bit length delta
                output.Add((byte)(0x80 | ((bestOffset >> 8) & 0x1F)));
                output.Add((byte)(bestOffset & 0xFF));
                output.Add((byte)(bestLen - MinMatchLength));
                pos += bestLen;
            }
            else
            {
                // Token 0: literal run (up to 127 bytes)
                int runStart = pos;
                int runLen = 1;
                pos++;

                while (pos < input.Length && runLen < 127)
                {
                    // Peek ahead for a worthwhile match
                    if (HasMatch(input, pos))
                        break;
                    runLen++;
                    pos++;
                }

                output.Add((byte)runLen);
                for (int i = 0; i < runLen; i++)
                    output.Add(input[runStart + i]);
            }
        }

        return output.ToArray();
    }

    public byte[] Decompress(ReadOnlySpan<byte> compressed)
    {
        var output = new List<byte>(compressed.Length * 2);
        int idx = 0;

        while (idx < compressed.Length)
        {
            byte header = compressed[idx++];
            if ((header & 0x80) != 0)
            {
                int offset = ((header & 0x1F) << 8) | compressed[idx++];
                int length = compressed[idx++] + MinMatchLength;
                int copyStart = output.Count - offset;

                for (int i = 0; i < length; i++)
                    output.Add(output[copyStart + i]);
            }
            else
            {
                int runLen = header;
                for (int i = 0; i < runLen; i++)
                    output.Add(compressed[idx++]);
            }
        }

        return output.ToArray();
    }

    private static bool HasMatch(ReadOnlySpan<byte> input, int pos)
    {
        if (pos + MinMatchLength > input.Length)
            return false;

        int searchStart = Math.Max(0, pos - (WindowSize - 1));
        for (int c = pos - 1; c >= searchStart; c--)
        {
            if (input[c] == input[pos] &&
                input[c + 1] == input[pos + 1] &&
                input[c + 2] == input[pos + 2])
            {
                return true;
            }
        }

        return false;
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})

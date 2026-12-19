---
title: "Gzip"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The gzip file format (RFC 1952) and compression pipeline, combining DEFLATE (LZ77 + Huffman coding) with a 10-byte header and CRC-32/ISIZE integrity trailer."
tags: ["Algorithms", "Compression"]
keywords: ["Gzip", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/gzip.png"
    alt: "Gzip algorithm thumbnail"
---

**Gzip** (GNU zip) is a lossless data compression format specified in **RFC 1952** and a companion command-line utility originally written by Jean-Loup Gailly and Mark Adler in 1992. It wraps the **DEFLATE** compression algorithm (RFC 1951)—which combines **LZ77** sliding-window matching with **Huffman coding**—inside a minimal framing format that supports streaming and integrity verification.

## File Format (RFC 1952)

{{< algo-sim algo="gzip" family="compression" gif="../../algorithms/gifs/gzip.gif" alt="Step-by-step visualization of Gzip" >}}

A gzip stream consists of one or more concatenated *members*. All multi-byte integers are stored in **little-endian** byte order.

| Offset / Section | Size (bytes) | Field | Description |
| :--- | :--- | :--- | :--- |
| Header `0..1` | 2 | `ID1`, `ID2` | Magic bytes `0x1F`, `0x8B` |
| Header `2` | 1 | `CM` | Compression method (`8` = DEFLATE) |
| Header `3` | 1 | `FLG` | Bit flags (`FTEXT`, `FHCRC`, `FEXTRA`, `FNAME`, `FCOMMENT`) |
| Header `4..7` | 4 | `MTIME` | Unix modification timestamp (0 if unavailable) |
| Header `8` | 1 | `XFL` | Extra flags (`2` = max compression, `4` = fastest) |
| Header `9` | 1 | `OS` | Operating system identifier (`255` = unknown) |
| Optional | variable | Extra fields | Present when corresponding bits in `FLG` are set |
| Payload | variable | Compressed data | Raw DEFLATE bitstream |
| Trailer `0..3` | 4 | `CRC32` | IEEE 802.3 CRC-32 of the uncompressed data |
| Trailer `4..7` | 4 | `ISIZE` | Uncompressed byte length modulo $2^{32}$ |

## How It Works

1. **Framing**: The encoder writes the 10-byte header (plus any optional metadata such as original filename).
2. **DEFLATE Compression**:
   - **LZ77 stage**: Scans the input using a 32 KiB sliding window, replacing repeated byte sequences with `(distance, length)` back-references.
   - **Entropy stage**: Encodes literals, lengths, and distances using either fixed or dynamic Huffman prefix codes.
3. **Integrity Trailer**: While streaming the input, the encoder updates a 32-bit cyclic redundancy check (`CRC32`) and counts input bytes modulo $2^{32}$ (`ISIZE`), appending both to the end of the member.
4. **Streaming Decompression**: A decoder verifies the magic bytes, decodes the DEFLATE bitstream into a 32 KiB ring buffer, computes the running CRC-32, and checks both `CRC32` and `ISIZE` at end-of-stream.

## Complexity and Trade-offs

- **Time Complexity**: $O(n)$ for decompression; $O(n)$ in practice for compression, with a configurable effort level controlling how aggressively the LZ77 hash chain searches for longer matches.
- **Space Complexity**: $O(1)$ working memory—the DEFLATE sliding window is bounded at $32\text{ KiB}$ ($32{,}768$ bytes), making gzip well suited for streaming pipelines and HTTP transfer encoding.
- **Gzip vs. ZIP**: ZIP archives compress each file independently and store a central directory at the end, enabling random access. Gzip compresses a single byte stream; archiving multiple files via `tar` before compressing (`.tar.gz`) achieves *solid compression* across file boundaries at the cost of sequential access.
- **Trade-offs**: Faster compression and lower memory usage than `bzip2` or `xz`, though modern codecs like `zstd` offer better compression ratios and higher decompression speeds.

## C# Implementation

The following self-contained C# implementation builds and parses valid RFC 1952 gzip streams around .NET's `DeflateStream` and computes the IEEE 802.3 CRC-32 checksum directly:

```csharp
using System;
using System.Buffers.Binary;
using System.IO;
using System.IO.Compression;

public static class GzipCodec
{
    private static readonly uint[] Crc32Table = BuildCrc32Table();

    private static uint[] BuildCrc32Table()
    {
        var table = new uint[256];
        const uint polynomial = 0xEDB88320u;
        for (uint i = 0; i < 256; i++)
        {
            uint crc = i;
            for (int j = 0; j < 8; j++)
            {
                crc = (crc & 1) != 0 ? (crc >> 1) ^ polynomial : crc >> 1;
            }
            table[i] = crc;
        }
        return table;
    }

    public static uint ComputeCrc32(ReadOnlySpan<byte> data)
    {
        uint crc = 0xFFFFFFFFu;
        foreach (byte b in data)
        {
            crc = Crc32Table[(crc ^ b) & 0xFF] ^ (crc >> 8);
        }
        return ~crc;
    }

    public static byte[] Compress(ReadOnlySpan<byte> input, CompressionLevel level = CompressionLevel.Optimal)
    {
        using var output = new MemoryStream();

        // 10-byte RFC 1952 header
        Span<byte> header = stackalloc byte[10];
        header.Clear();
        header[0] = 0x1F; // ID1
        header[1] = 0x8B; // ID2
        header[2] = 0x08; // CM = DEFLATE
        header[9] = 0xFF; // OS = unknown
        output.Write(header);

        // DEFLATE payload
        using (var deflate = new DeflateStream(output, level, leaveOpen: true))
        {
            deflate.Write(input);
        }

        // 8-byte trailer: CRC32 + ISIZE (little-endian)
        Span<byte> trailer = stackalloc byte[8];
        BinaryPrimitives.WriteUInt32LittleEndian(trailer[..4], ComputeCrc32(input));
        BinaryPrimitives.WriteUInt32LittleEndian(trailer[4..], unchecked((uint)input.Length));
        output.Write(trailer);

        return output.ToArray();
    }

    public static byte[] Decompress(ReadOnlySpan<byte> gzipData)
    {
        if (gzipData.Length < 18 || gzipData[0] != 0x1F || gzipData[1] != 0x8B || gzipData[2] != 0x08)
        {
            throw new InvalidDataException("Invalid gzip header.");
        }

        byte flags = gzipData[3];
        int offset = 10;

        if ((flags & 0x04) != 0) // FEXTRA
        {
            ushort xlen = BinaryPrimitives.ReadUInt16LittleEndian(gzipData.Slice(offset, 2));
            offset += 2 + xlen;
        }
        if ((flags & 0x08) != 0) // FNAME
        {
            while (gzipData[offset++] != 0) { }
        }
        if ((flags & 0x10) != 0) // FCOMMENT
        {
            while (gzipData[offset++] != 0) { }
        }
        if ((flags & 0x02) != 0) // FHCRC
        {
            offset += 2;
        }

        int payloadLength = gzipData.Length - offset - 8;
        if (payloadLength < 0)
        {
            throw new InvalidDataException("Truncated gzip stream.");
        }

        byte[] decompressed;
        using (var compressedStream = new MemoryStream(gzipData.Slice(offset, payloadLength).ToArray()))
        using (var deflate = new DeflateStream(compressedStream, CompressionMode.Decompress))
        using (var result = new MemoryStream())
        {
            deflate.CopyTo(result);
            decompressed = result.ToArray();
        }

        ReadOnlySpan<byte> trailer = gzipData[^8..];
        uint expectedCrc = BinaryPrimitives.ReadUInt32LittleEndian(trailer[..4]);
        uint expectedSize = BinaryPrimitives.ReadUInt32LittleEndian(trailer[4..]);

        if (ComputeCrc32(decompressed) != expectedCrc)
        {
            throw new InvalidDataException("CRC-32 mismatch.");
        }
        if (unchecked((uint)decompressed.Length) != expectedSize)
        {
            throw new InvalidDataException("ISIZE mismatch.");
        }

        return decompressed;
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})

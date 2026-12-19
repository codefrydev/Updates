---
title: "Fast syndrome-based hash"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A family of cryptographic hash functions whose pre-image and collision resistance reduce to NP-complete syndrome decoding problems."
tags: ["Algorithms", "Data Structures"]
keywords: ["Fast syndrome-based hash", "FSB", "Cryptography", "Hash function", "Syndrome decoding"]
cover:
    image: "algorithms/covers/fast-syndrome-based-hash.png"
    alt: "Fast syndrome-based hash algorithm thumbnail"
---

**Fast Syndrome-Based Hash (FSB)** is a family of cryptographic hash functions introduced by Daniel Augot, Matthieu Finiasz, and Nicolas Sendrier in 2003. Unlike traditional ARX or sponge-based hashes, FSB's compression function is grounded in coding theory: breaking it reduces to solving NP-complete syndrome decoding problems over $\mathbb{F}_2$.

## Compression Function

{{< algo-sim algo="fast-syndrome-based-hash" family="numerical" gif="../../algorithms/gifs/fast-syndrome-based-hash.gif" alt="Step-by-step visualization of Fast syndrome-based hash" >}}

FSB is parameterized by integers $n, r, w$ where $n > w$, $n / w$ is a power of two, and the input block size $s = w \log_2(n / w) > r$ ensures compression from $s$ bits to $r$ bits.

1. **Parity-check matrix**: Choose a random binary matrix $H \in \mathbb{F}_2^{r \times n}$ and partition it into $w$ submatrices $H_1, H_2, \dots, H_w$, each of dimension $r \times (n/w)$.
2. **Regular-word encoding**: Split an $s$-bit input block into $w$ chunks of $\log_2(n/w)$ bits each, interpreting them as column indices $s_1, s_2, \dots, s_w \in \{0, \dots, n/w - 1\}$. This bijectively maps the $s$-bit block to a *regular word* of length $n$ and Hamming weight $w$ (exactly one `1` bit in each block of size $n/w$).
3. **Syndrome computation**: XOR the selected column from each submatrix to produce the $r$-bit digest:

$$
\phi(s) = \bigoplus_{i=1}^{w} H_i[:, s_i]
$$

Arbitrary-length messages are hashed by chaining $\phi$ with the **Merkle–Damgård** construction (with length padding), and later variants apply a final compression step such as Whirlpool to shrink the large intermediate state to a standard digest size (e.g., 256 or 512 bits).

## Security Reductions

| Security Property | Underlying Problem | Status |
| :--- | :--- | :--- |
| **Pre-image resistance** | Regular Syndrome Decoding (RSD): find one column per $H_i$ summing to $S$ | NP-complete (worst-case) |
| **Collision resistance** | 2-Regular Null Syndrome Decoding (2-RNSD): find 0 or 2 columns per $H_i$ summing to $0$ | NP-complete (worst-case) |

### Key Trade-offs

- **Worst-case vs. average-case**: Worst-case NP-completeness does not automatically rule out structural attacks on specific parameterizations; early FSB variants were broken via linearization before parameters were strengthened.
- **Memory and speed**: Storing the random matrix $H$ requires significant memory compared to SHA-2/SHA-3, limiting use on constrained microcontrollers. Optimized variants such as **RFSB** (Bernstein & Lange, 2011) use quasi-cyclic/circulant matrices to achieve high hardware throughput.

## C# Implementation

The following C# implementation demonstrates the FSB compression function and Merkle–Damgård chaining over arbitrary byte arrays using deterministic pseudo-random submatrices $H_i$.

```csharp
using System;

public sealed class FastSyndromeHash
{
    private readonly int _w;           // Number of submatrices (blocks per input)
    private readonly int _bitsPerIdx;  // log2(n / w)
    private readonly int _colsPerSub;  // n / w
    private readonly int _rBytes;      // Output size r in bytes
    private readonly byte[][][] _subMatrices; // [w][colsPerSub][rBytes]

    public FastSyndromeHash(int rBytes = 16, int w = 32, int bitsPerIdx = 8, int seed = 0x517CC1B7)
    {
        _rBytes = rBytes;
        _w = w;
        _bitsPerIdx = bitsPerIdx;
        _colsPerSub = 1 << bitsPerIdx;

        // Input block size s = w * bitsPerIdx must exceed output size 8 * rBytes
        if (_w * _bitsPerIdx <= _rBytes * 8)
        {
            throw new ArgumentException("Parameters must satisfy w * bitsPerIdx > 8 * rBytes for compression.");
        }

        _subMatrices = new byte[_w][][];
        uint state = (uint)seed;
        for (int i = 0; i < _w; i++)
        {
            _subMatrices[i] = new byte[_colsPerSub][];
            for (int c = 0; c < _colsPerSub; c++)
            {
                byte[] col = new byte[_rBytes];
                for (int b = 0; b < _rBytes; b++)
                {
                    // Deterministic xorshift32 to populate H_i
                    state ^= state << 13;
                    state ^= state >> 17;
                    state ^= state << 5;
                    col[b] = (byte)(state & 0xFF);
                }
                _subMatrices[i][c] = col;
            }
        }
    }

    public byte[] ComputeHash(ReadOnlySpan<byte> message)
    {
        int sBytes = (_w * _bitsPerIdx) / 8;
        int rateBytes = sBytes - _rBytes; // Absorb rateBytes per block alongside _rBytes chaining state

        byte[] chain = new byte[_rBytes];
        byte[] block = new byte[sBytes];

        int offset = 0;
        while (offset + rateBytes <= message.Length)
        {
            Array.Copy(chain, 0, block, 0, _rBytes);
            message.Slice(offset, rateBytes).CopyTo(block.AsSpan(_rBytes));
            Compress(block, chain);
            offset += rateBytes;
        }

        // Merkle-Damgard 0x80 padding + length
        Array.Clear(block);
        Array.Copy(chain, 0, block, 0, _rBytes);
        int rem = message.Length - offset;
        message.Slice(offset, rem).CopyTo(block.AsSpan(_rBytes));
        block[_rBytes + rem] = 0x80;

        if (rem + 1 + 8 > rateBytes)
        {
            Compress(block, chain);
            Array.Clear(block);
            Array.Copy(chain, 0, block, 0, _rBytes);
        }

        ulong bitLen = (ulong)message.Length * 8;
        for (int i = 0; i < 8; i++)
        {
            block[sBytes - 1 - i] = (byte)(bitLen >> (8 * i));
        }
        Compress(block, chain);
        return chain;
    }

    private void Compress(byte[] inputBlock, byte[] output)
    {
        Array.Clear(output);
        // For bitsPerIdx == 8, each byte of inputBlock selects one column in H_i
        for (int i = 0; i < _w; i++)
        {
            int colIdx = inputBlock[i];
            byte[] col = _subMatrices[i][colIdx];
            for (int b = 0; b < _rBytes; b++)
            {
                output[b] ^= col[b];
            }
        }
    }

    public static void Main()
    {
        var fsb = new FastSyndromeHash();
        byte[] digest1 = fsb.ComputeHash("Fast Syndrome-Based Hash"u8);
        byte[] digest2 = fsb.ComputeHash("Fast Syndrome-Based Hash!"u8);

        Console.WriteLine($"Digest 1: {Convert.ToHexString(digest1)}");
        Console.WriteLine($"Digest 2: {Convert.ToHexString(digest2)}");
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})

---
title: "Sponge function"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A sponge function is a cryptographic construction with finite internal state that maps arbitrary-length input bit streams to arbitrary-length output bit streams."
tags: ["Algorithms", "Data Structures"]
keywords: ["Sponge function", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/sponge-function.png"
    alt: "Sponge function algorithm thumbnail"
---

In cryptography, a **sponge function** (or **sponge construction**) is a class of algorithms with a finite internal state that takes an input bit stream of any length and produces an output bit stream of any desired length. It serves as a unified framework for building cryptographic hash functions, extendable-output functions (XOFs), message authentication codes (MACs), stream ciphers, and authenticated encryption schemes—most famously **SHA-3 (Keccak)**.

## Construction

{{< algo-sim algo="sponge-function" family="numerical" gif="../../algorithms/gifs/sponge-function.gif" alt="Step-by-step visualization of Sponge function" >}}

A sponge function is defined by three components:

1. **State memory $S$** of width $b = r + c$ bits, partitioned into:
   - An outer **rate** section $R$ of $r$ bits (controls throughput).
   - An inner **capacity** section $C$ of $c$ bits (controls security).
2. **A permutation (or transformation) $f : \{0, 1\}^b \to \{0, 1\}^b$** that pseudorandomly mixes the $b$-bit state.
3. **A padding rule $\text{pad}(M, r)$** (commonly multi-rate padding `10*1`) that appends bits so the padded input length is a positive multiple of $r$.

## Operation

The sponge operates in two sequential phases starting from $S = 0^b$:

1. **Absorbing phase:** Split the padded input into $r$-bit blocks $P_0, P_1, \dots, P_{k-1}$. For each block:
   $$R \leftarrow R \oplus P_i, \qquad S \leftarrow f(S)$$
   The capacity $C$ is never directly XORed with input bits; it only changes through $f$.
2. **Squeezing phase:** Output $R$ as the next $r$ bits of digest/keystream, then apply $S \leftarrow f(S)$, repeating until the requested output length $\ell$ is reached (truncating the final block if needed).

### Variants

- **Duplex construction:** Alternates absorbing a single input block and squeezing an output block in one pass, enabling single-pass authenticated encryption (AEAD) and stateful PRNGs.
- **Overwrite mode:** Replaces $R$ with $P_i$ instead of XORing during absorption, reducing state storage between steps at the cost of requiring a permutation-safe padding scheme.

## Security and Trade-offs

Assuming $f$ behaves as an ideal random permutation, the sponge construction is indifferentiable from a random oracle up to $O(2^{c/2})$ calls to $f$:

| Property | Bound |
| :--- | :--- |
| Collision resistance | $2^{c/2}$ queries |
| Preimage resistance | $\min(2^{c/2}, 2^{\ell})$ queries |
| Second-preimage resistance | $2^{c/2}$ queries |
| Throughput per $f$-call | $r$ bits |

Because $b = r + c$ is fixed for a given permutation $f$, increasing the rate $r$ improves speed while decreasing the capacity $c$ reduces security margin. For example, SHA3-256 uses Keccak-$f[1600]$ with $r = 1088$ and $c = 512$ ($256$-bit collision resistance).

## C# Implementation

The following C# implementation demonstrates a complete sponge construction (absorbing, squeezing, and `10*1` multi-rate padding) over a $256$-bit state ($r = 128$ bits, $c = 128$ bits) using an ARX-style mixing permutation.

```csharp
using System;
using System.Buffers.Binary;
using System.Numerics;
using System.Text;

public sealed class SpongeFunction
{
    private const int StateWords = 4; // 4 x 64-bit = 256-bit state (b = 256)
    private const int RateBytes = 16; // r = 128 bits, c = 128 bits

    private readonly ulong[] _state = new ulong[StateWords];

    /// <summary>
    /// Simple 256-bit ARX permutation f(S) for demonstration.
    /// Production sponges use vetted permutations such as Keccak-f[1600] or Ascon-p.
    /// </summary>
    private void Permute()
    {
        for (int round = 0; round < 12; round++)
        {
            _state[0] ^= 0x9E3779B97F4A7C15UL + (ulong)round;

            _state[0] += _state[1];
            _state[1] = BitOperations.RotateLeft(_state[1], 13) ^ _state[0];
            _state[2] += _state[3];
            _state[3] = BitOperations.RotateLeft(_state[3], 17) ^ _state[2];

            (_state[1], _state[3]) = (_state[3], _state[1]);

            _state[0] += _state[1];
            _state[1] = BitOperations.RotateLeft(_state[1], 29) ^ _state[0];
            _state[2] += _state[3];
            _state[3] = BitOperations.RotateLeft(_state[3], 41) ^ _state[2];
        }
    }

    private void XorRateBlock(ReadOnlySpan<byte> block)
    {
        _state[0] ^= BinaryPrimitives.ReadUInt64LittleEndian(block[..8]);
        _state[1] ^= BinaryPrimitives.ReadUInt64LittleEndian(block[8..16]);
    }

    private void ReadRateBlock(Span<byte> destination)
    {
        BinaryPrimitives.WriteUInt64LittleEndian(destination[..8], _state[0]);
        if (destination.Length > 8)
        {
            var secondHalf = new byte[8];
            BinaryPrimitives.WriteUInt64LittleEndian(secondHalf, _state[1]);
            secondHalf.AsSpan(0, destination.Length - 8).CopyTo(destination[8..]);
        }
    }

    public byte[] Hash(ReadOnlySpan<byte> input, int outputLengthBytes)
    {
        Array.Clear(_state, 0, _state.Length);

        // 1. Pad input with 10*1 multi-rate padding to a multiple of RateBytes
        int paddedLen = ((input.Length / RateBytes) + 1) * RateBytes;
        byte[] padded = new byte[paddedLen];
        input.CopyTo(padded);
        padded[input.Length] ^= 0x01;
        padded[paddedLen - 1] ^= 0x80;

        // 2. Absorbing phase
        for (int offset = 0; offset < padded.Length; offset += RateBytes)
        {
            XorRateBlock(padded.AsSpan(offset, RateBytes));
            Permute();
        }

        // 3. Squeezing phase
        byte[] output = new byte[outputLengthBytes];
        int written = 0;
        while (written < outputLengthBytes)
        {
            int chunk = Math.Min(RateBytes, outputLengthBytes - written);
            ReadRateBlock(output.AsSpan(written, chunk));
            written += chunk;
            if (written < outputLengthBytes)
            {
                Permute();
            }
        }

        return output;
    }

    public static void Main()
    {
        var sponge = new SpongeFunction();
        byte[] digest = sponge.Hash(Encoding.UTF8.GetBytes("sponge-construction"), 32);
        Console.WriteLine($"Digest (256-bit): {Convert.ToHexString(digest)}");
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})

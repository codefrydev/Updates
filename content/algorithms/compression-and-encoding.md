---
title: "Compression, Coding, and Media Codecs"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Entropy coding, dictionary compression, transforms, universal codes, and lossless/lossy image and audio codecs."
tags: ["Algorithms", "Compression", "Encoding"]
keywords: ["Huffman coding", "DEFLATE", "Zstandard", "Brotli", "LZ77", "FLAC", "PNG"]
cover:
    image: "algorithms/covers/compression-and-encoding.png"
    alt: "Compression, Coding, and Media Codecs algorithm thumbnail"
---

Data compression reduces storage and bandwidth by exploiting statistical redundancy (**Lossless compression**) or perceptual irrelevance (**Lossy compression**).

## Entropy & Variable-Length Coding

{{< algo-sim algo="compression-and-encoding" family="compression" gif="../../algorithms/gifs/compression-and-encoding.gif" alt="Step-by-step visualization of Compression, Coding, and Media Codecs" >}}

**Entropy encoding** assigns shorter bit sequences to more frequent symbols:

- **Huffman coding** & **Adaptive Huffman coding**: Optimal prefix-free symbol codes (static or dynamic).
- **Shannon coding** & **Shannon–Fano coding**: Early prefix-coding schemes based on symbol probabilities.
- **Arithmetic coding**, **Range encoding**, and **Context-adaptive binary arithmetic coding (CABAC)**: Encode entire messages as intervals, approaching Shannon entropy.
- **Prediction by partial matching (PPM)**, **Context tree weighting (CTW)**, and **PAQ**: High-ratio statistical context modeling.

### Universal & Integer Codes

- **Universal code**: Prefix codes mapping arbitrary positive integers to bitstrings:
  - **Unary coding**, **Golomb coding**, **Elias gamma coding**, **Elias delta coding**, **Elias omega coding**, **Exponential-Golomb coding**, and **NegaFibonacci coding**.
- **Gray code**: Binary numeral system where consecutive values differ by a single bit.

## Dictionary & Transform-Based Compression

- **Run-length encoding (RLE)**, **Delta encoding**, and **Incremental encoding**: Encode repeated runs or differences between consecutive values.
- **Burrows–Wheeler transform (BWT)** & **Move-to-front transform (MTF)**: Permute data into locally repetitive runs (used in **Bzip2**).
- **Dictionary coder** family:
  - **LZ77 and LZ78**: Sliding-window and explicit-dictionary foundations.
  - **Lempel–Ziv–Welch (LZW)**: Used in GIF and classic Unix `compress`.
  - **DEFLATE** (LZ77 + Huffman) & **Gzip**: Standard web and archive compression.
  - **Brotli** & **Zstandard (zstd)**: Modern high-speed, high-ratio web/system codecs.
  - **Lempel–Ziv–Markov chain algorithm (LZMA)**, **Lempel–Ziv–Oberhumer (LZO)**, **Lzop**, **LZJB**, **LZX**, and **Microsoft Point-to-Point Compression (MPPC)**.

## Image, Texture & Audio Codecs

- **Images & Textures**: **Portable Network Graphics (PNG)** (DEFLATE + filtering), **Adam7 algorithm** (7-pass interlacing), **Fractal compression**, and **S3 Texture Compression (S3TC)** for GPU textures.
- **Lossless Audio**: **FLAC**, **Apple Lossless (ALAC)**, **WavPack**, **Monkey's Audio**, **OptimFROG**, **TTA**, and **Meridian Lossless Packing (MLP)**.
- **Lossy Audio & Speech**: **Dolby Digital**, **Dolby E**, **DTS**, **ADX**, **Speex**, plus **Companding** curves (**A-law algorithm** and **Μ-law algorithm**).

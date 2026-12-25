---
title: "Wave collapse art"
author: "PrashantUnity"
weight: 99
date: 2024-07-20T00:00:00-07:00
lastmod: 2026-12-25T16:45:00+05:30
dateString: Jul 2024
description: "Constraint-based procedural images in C#."
#canonicalURL: "https://canonical.url/to/page"
cover:
    image: "cover.jpg" # image path/url
    alt: "Wave collapse art generated with road tiles" # alt text
    #caption: "Optical Character Recognition"  display caption under cover 

tags: [ "C Sharp", "SkiaSharp", "Use Image", "Skia", "Image", "Algorithms", "Procedural Generation" ]
keywords: [ "NET", "codefrydev", "C Sharp", "CFD", "SkiaSharp", "Wave Function Collapse", "WFC", "Procedural Generation", "Skia" ]
---

Explore the algorithm live before diving into the code. You can step through every collapse and propagation ripple, switch between **True WFC** and the **original post's Greedy Scanline loop**, upload your own tiles or any image (Overlapping `N×N` model), draw custom pixels, inspect Shannon entropy and elimination reasons, generate batches in a background Web Worker, and export PNG, SVG, GIF, WebM, Sprite Atlas, JSON rulepacks, ZIP kits, or synced C# SkiaSharp code.

{{< wfc-studio >}}

> **Note — Greedy Scanline vs. True Wave Function Collapse:** The original C# snippet below loops row-by-row and picks a random tile that matches only the already-placed **Left** and **Top** neighbors (`FindEntity`). That is a **greedy scanline matcher**, not full Wave Function Collapse. Use the **Solver** dropdown in the studio above to race them on the exact same seed and see the difference:
>
> | Aspect | Greedy Scanline (Original Code) | True WFC (Studio Default) |
> |---|---|---|
> | Cell state | Single placed tile (or empty) | Full superposition bitset of possible tiles |
> | Next cell | Fixed left-to-right, top-to-bottom | Minimum **Shannon entropy** $H = \ln(\sum w) - \frac{\sum w \ln w}{\sum w}$ |
> | Constraint spread | Only checks Top & Left | **AC-4 propagation wave** across N, E, S, W |
> | Dead ends | `ls.First()` crashes if empty | Automatic restart or **backtracking** undo stack |

## Concept

**Imagine each image as a collection of small boxes arranged in different positions. Each image has four sides, and our goal is to determine how these images can connect to one another based on the configuration of these sides.**


<style>
.wfc-concept-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(56px, 64px));
  gap: 2px;
  justify-content: start;
  margin: 1rem 0;
}

.wfc-concept-item img {
  width: 64px;
  height: 64px;
  object-fit: cover;
  display: block;
  border: 1px solid var(--border);
  background: #fff;
  box-sizing: border-box;
}
</style>

<div class="wfc-concept-grid">
    <div class="wfc-concept-item"><img src="./TL.png" alt="Tile 1: TL.png (open right, bottom)"></div>
    <div class="wfc-concept-item"><img src="./LRB.png" alt="Tile 2: LRB.png (open left, right, bottom)"></div>
    <div class="wfc-concept-item"><img src="./LR.png" alt="Tile 3: LR.png (open left, right)"></div>
    <div class="wfc-concept-item"><img src="./L.png" alt="Tile 4: L.png (open left)"></div>
    <div class="wfc-concept-item"><img src="./SL.png" alt="Tile 5: SL.png (open right)"></div>
    <div class="wfc-concept-item"><img src="./LRTB.png" alt="Tile 6: LRTB.png (open all sides)"></div>
    <div class="wfc-concept-item"><img src="./TR.png" alt="Tile 7: TR.png (open left, bottom)"></div>
    <div class="wfc-concept-item"><img src="./B.png" alt="Tile 8: B.png (open bottom)"></div>
    <div class="wfc-concept-item"><img src="./STR.png" alt="Tile 9: STR.png (open top, right)"></div>
    <div class="wfc-concept-item"><img src="./TLR.png" alt="Tile 10: TLR.png (open top, left, right)"></div>
    <div class="wfc-concept-item"><img src="./TBR.png" alt="Tile 11: TBR.png (open top, left, bottom)"></div>
    <div class="wfc-concept-item"><img src="./TB.png" alt="Tile 12: TB.png (open top, bottom)"></div>
    <div class="wfc-concept-item"><img src="./TBL.png" alt="Tile 13: TBL.png (open top, right, bottom)"></div>
    <div class="wfc-concept-item"><img src="./BTL.png" alt="Tile 14: BTL.png (open top, left)"></div>
    <div class="wfc-concept-item"><img src="./T.png" alt="Tile 15: T.png (open top)"></div>
</div> 


Let's take the example of an image:

- Image tagged with **1** from the collection above is made up of small boxes and has two open sides and two closed sides.
- We represent open sides as **1** and closed sides as **0**.
- The sides are labeled as follows:
  - Left (L): 0
  - Right (R): 1
  - Top (T): 0
  - Bottom (B): 1

To connect this image to another on the right side, the adjacent image must have an open left side.

Therefore, images that can potentially connect are those with an opening on their left side: **2, 3, 4, 6, 7, 10, 11, and 14**. We can choose any of these images randomly to connect to the first image.

This approach can be applied to all other images to determine possible connections, allowing us to piece together the images like a puzzle based on the arrangement of open and closed sides.

> Tip: The 15-tile set intentionally omits the empty `0000` (all-closed) tile. Toggle **"Add Missing 0000 Blank Tile"** inside the studio's **Controls** tab to see how adding that single tile changes the density and layout!

## Applying Above Concept

Requirements

- VS Code
- SkiaSharp
- C# as programming language
- Clean unnumbered road tiles used in this project:
<a href="./asset.zip" download>
**Download Images (`asset.zip`)**
</a>

*(Want a complete runnable true-WFC C# project using your custom tiles, weights, and grid size? Open the **Export & Code** tab in the studio above and click **Full C# Asset Kit ZIP**.)*

## Original Greedy Scanline Code Behind

### Import Skia Library

```csharp
#r "nuget:SkiaSharp"
using SkiaSharp;
using System.IO;
```

### Model class for each Cell

Creating a model to hold each tile's open/closed edge flags and image path:

```csharp
public class Entity
{
    public int L { get; set; } = -1;
    public int R { get; set; } = -1;
    public int T { get; set; } = -1;
    public int B { get; set; } = -1;
    public string Path { get; set; } = string.Empty;
}
```

### Base Directory where all image files will be located

Location of the folder containing the extracted `asset/` images:

```csharp
var baseDir = "./asset"; // Replace with the path where you extracted asset.zip
```

### Creation Model Relation for each image

Creating a model entry for each image with its edge opening flags (`1` = open, `0` = closed):

```csharp
List<Entity> listOfEntity =
[
    new()
    {
        Path = Path.Combine(baseDir,"B.png"),
        B =1,
        L =0,
        T =0,
        R =0
    },
    new()
    {
        Path = Path.Combine(baseDir,"BTL.png"),
        B =0,
        L =1,
        T =1,
        R =0
    },
    new()
    {
        Path = Path.Combine(baseDir,"L.png"),
        B =0,
        L =1,
        T =0,
        R =0
    },
    new()
    {
        Path = Path.Combine(baseDir,"LR.png"),
        B =0,
        L =1,
        T =0,
        R =1
    },
    new()
    {
        Path = Path.Combine(baseDir,"LRB.png"),
        B =1,
        L =1,
        T =0,
        R =1
    },
    new()
    {
        Path = Path.Combine(baseDir,"LRTB.png"),
        B =1,
        L =1,
        T =1,
        R =1
    },
    new()
    {
        Path = Path.Combine(baseDir,"SL.png"),
        B =0,
        L =0,
        T =0,
        R =1
    },
    new()
    {
        Path = Path.Combine(baseDir,"STR.png"),
        B =0,
        L =0,
        T =1,
        R =1
    },
    new()
    {
        Path = Path.Combine(baseDir,"T.png"),
        B =0,
        L =0,
        T =1,
        R =0
    },
    new()
    {
        Path = Path.Combine(baseDir,"TB.png"),
        B =1,
        L =0,
        T =1,
        R =0
    },
    new()
    {
        Path = Path.Combine(baseDir,"TBL.png"),
        B =1,
        L =0,
        T =1,
        R =1
    },
    new()
    {
        Path = Path.Combine(baseDir,"TBR.png"),
        B =1,
        L =1,
        T =1,
        R =0
    },
    new()
    {
        Path = Path.Combine(baseDir,"TL.png"),
        B =1,
        L =0,
        T =0,
        R =1
    },
    new()
    {
        Path = Path.Combine(baseDir,"TLR.png"),
        B =0,
        L =1,
        T =1,
        R =1
    },
    new()
    {
        Path = Path.Combine(baseDir,"TR.png"),
        B =1,
        L =1,
        T =0,
        R =0
    }

];
```

### Fisher–Yates Shuffling to Randomise Data

```csharp
void ShuffledArray<T>(List<T> array)
{
    var rand = new Random();
    for (int i = 0; i < array.Count; i++)
    {
        var randIndex = rand.Next(i, array.Count);
        var tempItem = array[randIndex];
        array[randIndex] = array[i];
        array[i] = tempItem;
    }
}
```

### Draw Image on SKCanvas Function

```csharp
void DrawImage(string path, SKCanvas canvas, float x = 0, float y = 0)
{
    using (var inputStream = File.OpenRead(path))
    {
        using (var inputBitmap = SKBitmap.Decode(inputStream))
        {
            canvas.DrawBitmap(inputBitmap, x * 64, y * 64);
        }
    }
}
```

### Find Matching Neighbours and Return a Random Element

```csharp
Entity? FindEntity(int row, int col, List<List<Entity>> matrix)
{
    var ls = new List<Entity>();
    foreach (var item in listOfEntity)
    {
        if (row == 0)
        {
            if (item.L == matrix[row][col - 1].R && item.T != 1)
            {
                ls.Add(item);
            }
        }
        else if (col == 0)
        {
            if (item.T == matrix[row - 1][col].B && item.L != 1)
            {
                ls.Add(item);
            }
        }
        else if (item.T == matrix[row - 1][col].B && item.L == matrix[row][col - 1].R)
        {
            ls.Add(item);
        }
    }

    if (ls.Count == 0) return null; // Dead end — switch to true WFC + backtracking!
    ShuffledArray(ls);
    return ls[0];
}
```

## Setting Up SKCanvas and Calling All Other Methods

```csharp
int width = 2560;
int height = 1280;
int step = 64;
SKBitmap bmp = new(width, height);
SKCanvas canvas = new(bmp);
canvas.Clear(SKColor.Parse("#fff"));

var matrix = new List<List<Entity>>();
for (var i = 0; i < height; i += step)
{
    var cell = new List<Entity>();
    for (var j = 0; j < width; j += step)
    {
        cell.Add(new());
    }
    matrix.Add(cell);
}

for (int i = 0; i < matrix.Count; i++)
{
    for (int j = 0; j < matrix[0].Count; j++)
    {
        if (i == 0 && j == 0)
        {
            matrix[0][0].Path = Path.Combine(baseDir, "TL.png");
            matrix[0][0].L = 0;
            matrix[0][0].R = 1;
            matrix[0][0].B = 1;
            matrix[0][0].T = 0;
            DrawImage(matrix[0][0].Path, canvas, j, i);
            continue;
        }
        var next = FindEntity(i, j, matrix);
        if (next is null) continue;
        matrix[i][j] = next;
        DrawImage(matrix[i][j].Path, canvas, j, i);
    }
}

// For saving the image as a file
using (SKFileWStream fs = new("image.jpg"))
{
    bmp.Encode(fs, SKEncodedImageFormat.Jpeg, quality: 50);
}
bmp.Display();
```

**Thumbnail of this page is generated with the clean road tile solver above plus crisp title typography.**

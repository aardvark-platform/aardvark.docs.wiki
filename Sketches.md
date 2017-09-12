stuff from various readme files.

# Aardvark.Base

This library contains data types and algorithms commonly used in computer graphics, like
* basic vector/matrix/color/range types ([Vector/Matrices Cheatsheet](https://github.com/aardvark-platform/aardvark.docs/wiki/Vectors-and-Matrices))
* transformation utilities (e.g. quaternions, ...) ([Transformations Cheatsheet](https://github.com/aardvark-platform/aardvark.docs/wiki/Transformations))
* geometric primitives (e.g. triangle, polygon, line, etc.) ([Geometry Cheatsheet](https://github.com/aardvark-platform/aardvark.docs/wiki/Geometry))
* efficient tensor library (Vector, Matrix, Volume, Tensor4)
* sorting algorithms (dual-pivot quick sort, timsort, etc.)
* minimum spanning tree / shortest path / etc.
* polynomial solver / LU-Factorization / QR-Factorization
* ...

Aardvark.Base is also distributed as a binary package via [NuGet](https://www.nuget.org/packages/Aardvark.Base/)!

## Aardvark Platform (sketch 1)
Our **quickstart** for [Windows](https://github.com/aardvark-platform/aardvark.docs/wiki/Quickstart-Windows) and [Linux](https://github.com/aardvark-platform/aardvark.docs/wiki/Quickstart-Linux) smoothes the path for your Aardvark experience! 

Do not forget to checkout our [wiki](https://github.com/aardvarkplatform/aardvark.docs/wiki) and various [examples](https://github.com/aardvark-platform/aardvark.docs), where your contriubtion is very welcomed!

## Aardvark Platform (sketch 2)
Our **quickstart** for [Windows](https://github.com/aardvark-platform/aardvark.docs/wiki/Quickstart-Windows) and [Linux](https://github.com/aardvark-platform/aardvark.docs/wiki/Quickstart-Linux) smoothes the path for your Aardvark experience! 

Do not forget to check out our [wiki](https://github.com/aardvarkplatform/aardvark.docs/wiki) and various [examples](https://github.com/aardvark-platform/aardvark.docs/wiki/Gallery), where your contributions are very welcome!

# Aardvark.Rendering

In order to use F# interactive with Aardvark.Rendering make sure you are using the 64bit version of fsi.exe (fsharpi.exe on linux). 
For windows, in order to use the visual studio integrated interactive shell, go to Tools/Options/F#  and 64bit interactive to true.
On Linux, make sure to use a 64bit mono and all is fine.

Tutorials can be found here:
https://github.com/aardvark-platform/aardvark.rendering/tree/master/src/Demo/Examples
- [Tutorial: Terrain Generator](https://aszabo314.github.io/stuff/terraingenerator.html)
- "Hello World": https://github.com/aardvark-platform/aardvark.rendering/blob/master/src/Demo/Examples/HelloWorld.fs
- a version of Hello World based on Aardvark.Rendering.Interactive (lightweight abstraction for application setup in examples): https://github.com/aardvark-platform/aardvark.rendering/blob/master/src/Demo/Examples/Tutorial.fs ... Note that this file can be executed in the F# interactive shell

[1]: https://www.microsoft.com/en-us/download/details.aspx?id=48179